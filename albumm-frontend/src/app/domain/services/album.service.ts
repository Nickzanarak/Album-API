import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root' 
})
export class AlbumService {
  private http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5000/api/Album';
  

  private convertToFormData(albumData: any, file: File | null, songs: any[], isEdit: boolean = false): FormData {
    const formData = new FormData();

    if (isEdit) formData.append('Album.Id', albumData.id.toString());
    formData.append('Album.Name', albumData.name);
    formData.append('Album.Description', albumData.description || '');

    if (file) {
      formData.append('File', file);
    }
    songs.forEach((song: any, index: number) => {
      if (isEdit) {
        formData.append(`Songs[${index}].Id`, (song.id ?? 0).toString());
        formData.append(`Songs[${index}].Name`, song.name);
      } else {
        formData.append(`SongNames[${index}]`, song.name);
      }
    });

    return formData;
  }

  getAlbums(searchText: string = ''): Observable<any[]> {
    const url = `${this.apiUrl}?searchString=${searchText}`;
    return this.http.get<any[]>(url);
  }

  getAlbumById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  createAlbum(albumData: any, file: File | null, songs: any[]): Observable<any> {
    const formData = this.convertToFormData(albumData, file, songs, false);
    return this.http.post(this.apiUrl, formData);
  }

  updateAlbum(id: number, albumData: any, file: File | null, songs: any[]): Observable<any> {
    const formData = this.convertToFormData(albumData, file, songs, true);
    return this.http.put(`${this.apiUrl}/${id}`, formData);
  }

  deleteAlbum(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}