import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { VideoGame } from '../../models/video-game.model';
import { VideoGameService } from '../../services/video-game.service';

@Component({
  selector: 'app-edit',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './edit.component.html',
  styleUrl: './edit.component.css'
})
export class EditComponent implements OnInit {
  game: VideoGame = {
    id: 0,
    title: '',
    publisher: '',
    genre: '',
    releaseYear: new Date().getFullYear(),
    price: 0
  };
  isNew = true;
  loading = false;
  error = '';
  validationErrors: string[] = [];

  constructor(
    private gameService: VideoGameService,
    private router: Router,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    console.log('Edit component ngOnInit, id:', id);
    if (id && id !== 'new') {
      this.isNew = false;
      this.loadGame(parseInt(id, 10));
    } else {
      console.log('New game mode');
      this.isNew = true;
      this.loading = false;
      this.cdr.detectChanges();
    }
  }

  loadGame(id: number): void {
    console.log('Loading game with id:', id);
    this.loading = true;
    this.cdr.detectChanges();
    this.gameService.getById(id).subscribe({
      next: (data) => {
        console.log('Game loaded:', data);
        this.game = data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error loading game:', err);
        this.error = 'Failed to load game.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  validate(): boolean {
    this.validationErrors = [];

    if (!this.game.title || this.game.title.trim() === '') {
      this.validationErrors.push('Title is required.');
    }
    if (!this.game.publisher || this.game.publisher.trim() === '') {
      this.validationErrors.push('Publisher is required.');
    }
    if (!this.game.genre || this.game.genre.trim() === '') {
      this.validationErrors.push('Genre is required.');
    }
    if (this.game.releaseYear < 1950 || this.game.releaseYear > new Date().getFullYear() + 5) {
      this.validationErrors.push('Release year must be between 1950 and ' + (new Date().getFullYear() + 5) + '.');
    }
    if (this.game.price < 0) {
      this.validationErrors.push('Price cannot be negative.');
    }

    return this.validationErrors.length === 0;
  }

  save(): void {
    if (!this.validate()) {
      this.cdr.detectChanges();
      return;
    }

    this.loading = true;
    this.error = '';
    this.cdr.detectChanges();

    if (this.isNew) {
      this.gameService.create(this.game).subscribe({
        next: () => {
          this.loading = false;
          this.cdr.detectChanges();
          this.router.navigate(['/']);
        },
        error: (err) => {
          this.error = 'Failed to create game.';
          this.loading = false;
          this.cdr.detectChanges();
          console.error('Error creating game:', err);
        }
      });
    } else {
      this.gameService.update(this.game.id, this.game).subscribe({
        next: () => {
          this.loading = false;
          this.cdr.detectChanges();
          this.router.navigate(['/']);
        },
        error: (err) => {
          this.error = 'Failed to update game.';
          this.loading = false;
          this.cdr.detectChanges();
          console.error('Error updating game:', err);
        }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/']);
  }
}
