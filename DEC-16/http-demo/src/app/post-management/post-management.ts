import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PostService, Post } from '../post-service';

@Component({
  selector: 'app-post-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './post-management.html'
})
export class PostManagement implements OnInit {
  private postService = inject(PostService);

  posts = signal<Post[]>([]);
  selectedPost = signal<Post | null>(null);
  error = signal<string>('');
  message = signal<string>('');

  searchId: number | null = null;
  title = '';
  body = '';
  editId: number | null = null;

  ngOnInit(): void {
    this.loadPosts();
  }

  loadPosts(): void {
    this.error.set('');
    this.postService.getAll().subscribe({
      next: (data) => this.posts.set(data.slice(0, 10)),
      error: () => this.error.set('Failed to load posts')
    });
  }

  findPost(): void {
    this.error.set('');
    this.selectedPost.set(null);
    if (!this.searchId || this.searchId <= 0) {
      this.error.set('Invalid post ID');
      return;
    }
    this.postService.getById(this.searchId).subscribe({
      next: (data) => this.selectedPost.set(data),
      error: () => this.error.set('Post not found (Invalid ID)')
    });
  }

  savePost(): void {
    this.error.set('');
    this.message.set('');
    if (!this.title.trim() || !this.body.trim()) {
      this.error.set('Title and body are required');
      return;
    }

    const payload: Post = { title: this.title, body: this.body, userId: 1 };

    if (this.editId) {
      this.postService.update(this.editId, payload).subscribe({
        next: (updated) => {
          this.posts.update(list =>
            list.map(p => (p.id === this.editId ? { ...p, ...updated } : p))
          );
          this.message.set(`Post ${this.editId} updated`);
          this.resetForm();
        },
        error: () => this.error.set('Invalid post ID for update')
      });
    } else {
      this.postService.create(payload).subscribe({
        next: (created) => {
          this.posts.update(list => [created, ...list]);
          this.message.set('Post created');
          this.resetForm();
        },
        error: () => this.error.set('Failed to create post')
      });
    }
  }

  editPost(post: Post): void {
    this.editId = post.id ?? null;
    this.title = post.title;
    this.body = post.body;
  }

  deletePost(id?: number): void {
    this.error.set('');
    this.message.set('');
    if (!id || id <= 0) {
      this.error.set('Invalid post ID');
      return;
    }
    this.postService.delete(id).subscribe({
      next: () => {
        this.posts.update(list => list.filter(p => p.id !== id));
        this.message.set(`Post ${id} deleted`);
      },
      error: () => this.error.set('Invalid post ID for delete')
    });
  }

  resetForm(): void {
    this.editId = null;
    this.title = '';
    this.body = '';
  }
}