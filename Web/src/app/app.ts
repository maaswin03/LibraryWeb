import { Component, signal, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { BookService } from './book.service';
import { Book } from './book.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  private bookService = inject(BookService);
  
  protected readonly title = signal('Library Web');
  protected books = signal<Book[]>([]);
  protected loading = signal(false);

  fetchBooks() {
    this.loading.set(true);
    this.bookService.getBooks().subscribe({
      next: (data) => {
        this.books.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error fetching books:', err);
        this.loading.set(false);
      }
    });
  }
}
