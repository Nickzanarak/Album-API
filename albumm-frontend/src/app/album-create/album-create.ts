import { Component, inject, Output, EventEmitter } from '@angular/core'; 
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { AlbumService } from '../domain/services/album.service';

@Component({
  selector: 'app-album-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './album-create.html' 
})
export class AlbumCreateComponent {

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
      name: ['', Validators.required],
      description: [''],
      songs: this.fb.array([]) 
    });
  }

  get songForms() {
    return this.albumForm.get('songs') as FormArray;
  }

  addSong() {
    this.songForms.push(this.fb.group({ name: ['', Validators.required] }));
  }

  removeSong(index: number) {
    this.songForms.removeAt(index);
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      this.showFileError = false;
      const reader = new FileReader();
      reader.onload = () => this.previewImage = reader.result as string;
      reader.readAsDataURL(file);
    }
  }

  saveAlbum() {

    if (!this.selectedFile) {
      this.showFileError = true;
      return;
    }
      this.albumService.createAlbum(
      this.albumForm.value,      // ส่งวัตถุ { name, description }
      this.selectedFile,         // ส่งไฟล์ File
      this.albumForm.value.songs // ส่งอาเรย์ของเพลง
    ).subscribe({
      next: () => {
        this.saveComplete.emit();
      },
      error: (err) => {
        console.error('Create Error:', err);
        alert('เกิดข้อผิดพลาดในการบันทึกข้อมูล');
      }
    });
  }


  onBack(event?: Event) {
    if (event) {
      event.preventDefault();
      event.stopPropagation();
    }
    this.cancel.emit();
  }

  onFileCancel(event: Event) {
    event.preventDefault();
    event.stopPropagation();
  }
}