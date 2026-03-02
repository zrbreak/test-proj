import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { VideoGame } from '../../models/video-game.model';
import { VideoGameService } from '../../services/video-game.service';

@Component({
  selector: 'app-browse',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './browse.component.html',
  styleUrl: './browse.component.css'
})
export class BrowseComponent implements OnInit {
  games: VideoGame[] = [];
  loading = true;
  error = '';

  constructor(
    private gameService: VideoGameService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadGames();
  }

  loadGames(): void {
    console.log('loadGames() called');
    this.loading = true;
    this.cdr.detectChanges();
    this.gameService.getAll().subscribe({
      next: (data) => {
        console.log('Received data:', data);
        console.log('Data type:', typeof data);
        console.log('Is array:', Array.isArray(data));
        this.games = data;
        this.loading = false;
        console.log('Loading set to false, games array length:', this.games.length);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error loading games:', err);
        this.error = 'Failed to load video games. Please ensure the API is running.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  deleteGame(id: number): void {
    if (confirm('Are you sure you want to delete this game?')) {
      this.gameService.delete(id).subscribe({
        next: () => {
          this.games = this.games.filter(g => g.id !== id);
        },
        error: (err) => {
          this.error = 'Failed to delete game.';
          console.error('Error deleting game:', err);
        }
      });
    }
  }
}
