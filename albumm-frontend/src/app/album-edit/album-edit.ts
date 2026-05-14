import { Component, inject, Input, OnInit, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { AlbumService } from '../domain/services/album.service';

@Component({
  selector: 'app-album-edit',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './album-edit.html'
})
export class AlbumEditComponent implements OnInit {

  @Input() albumId!: number; 
  @Output() saveComplete = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();

  albumForm: FormGroup;
  previewImage: string | null = null;
  selectedFile: File | null = null;
  showFileError: boolean = false;

  private albumService = inject(AlbumService);
  private fb = inject(FormBuilder);

  constructor() {
    this.albumForm = this.fb.group({
      id: [0], 
      name: ['', Validators.required],
      description: [''],
      songs: this.fb.array([])
    });
  }

  ngOnInit() {
    this.loadAlbumData();
  }

  loadAlbumData() {
    this.albumService.getAlbumById(this.albumId).subscribe({
      next: (data) => {
        console.log('Data from API:', data);
        this.albumForm.patchValue({
          id: data.id,
          name: data.name,
          description: data.description
        });

        if (data.file && data.file.filePath) {
          this.previewImage = 'http://localhost:5000' + data.file.filePath;
        }

        const songArray = this.albumForm.get('songs') as FormArray;
        songArray.clear();
        data.songs.forEach((song: any) => {
          songArray.push(this.fb.group({
            id: [song.id], 
            name: [song.name, Validators.required]
          }));
        });
      },
      error: (err) => alert('ไม่สามารถโหลดข้อมูลได้')
    });
  }

  get songForms() {
    return this.albumForm.get('songs') as FormArray;
  }

  addSong() {
    this.songForms.push(this.fb.group({ id: [0], name: ['', Validators.required] }));
  }

  removeSong(index: number) {
    this.songForms.removeAt(index);
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      const reader = new FileReader();
      reader.onload = () => this.previewImage = reader.result as string;
      reader.readAsDataURL(file);
    }
  }

  saveAlbum() {

    if (this.albumForm.invalid) {
      return;
    }
      this.albumService.updateAlbum(
      this.albumId,               // 1. id ของอัลบั้ม
      this.albumForm.value,       // 2. ข้อมูลอัลบั้ม (id, name, description)
      this.selectedFile,          // 3. ไฟล์รูปภาพ (เป็น null ได้ถ้าไม่ได้เปลี่ยนรูป)
      this.albumForm.value.songs  // 4. รายชื่อเพลงพร้อม Id
    ).subscribe({
      next: () => {
        this.saveComplete.emit();
      },
      error: (err) => {
        console.error('Update Error:', err);
        alert('เกิดข้อผิดพลาดในการอัปเดตข้อมูล');
      }
    });
  }

  onBack() {
    this.cancel.emit();
  }

  onFileCancel(event: Event) {
    event.preventDefault();
    event.stopPropagation();
  }
}