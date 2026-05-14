import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AlbumCreateComponent } from './album-create/album-create'; 
import { AlbumEditComponent } from './album-edit/album-edit';
import { FormsModule } from '@angular/forms';
import { AlbumService } from './domain/services/album.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, AlbumCreateComponent,AlbumEditComponent,FormsModule], 
  templateUrl: './app.html'
})
export class AppComponent implements OnInit {
  albums: any[] = [];
  isCreatePage = false;
  isEditPage = false;
  selectedAlbumId = 0;
  searchText: string = '';

  private albumService = inject(AlbumService);

  ngOnInit() {
    this.fetchAlbums();
  }

  fetchAlbums() {
    this.albumService.getAlbums(this.searchText).subscribe({
      next: (data) => this.albums = data,
      error: (err) => console.error(err)
    });
  }

  deleteAlbum(id: number) {
    this.albumService.deleteAlbum(id).subscribe({
      next: () => this.fetchAlbums(),
      error: (err) => console.error(err)
    });
  }

  // ฟังก์ชันสำหรับรับเหตุการณ์เมื่อบันทึกเสร็จจากหน้า Create เพื่อกลับมาหน้าหลัก
  onSaveComplete() {
    this.isCreatePage = false;
    this.fetchAlbums();
  }

  

  //Edit
  editAlbum(id: number) {
    this.selectedAlbumId = id;
    this.isEditPage = true;
  }

  onEditComplete() {
    this.isEditPage = false;
    this.fetchAlbums(); 
  }

  
}