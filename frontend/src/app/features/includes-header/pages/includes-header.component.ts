import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-includes-header',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './includes-header.component.html',
  styleUrls: ['./includes-header.component.scss']
})
export class IncludesHeaderComponent {
  // TODO: wire up reactive form and service
}
