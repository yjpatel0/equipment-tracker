import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EquipmentService } from '../services/equipment.service';
import { Equipment, EquipmentDto } from '../models/equipment.model';

@Component({
  selector: 'app-equipment-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './equipment-list.component.html',
  styleUrls: ['./equipment-list.component.css']
})
export class EquipmentListComponent implements OnInit {
  equipment: Equipment[] = [];
  statusFilter = '';
  loading = false;
  errorMessage = '';

  // Model for the "add new equipment" form
  newEquipment: EquipmentDto = {
    name: '',
    category: '',
    location: '',
    status: 'Active',
    installedDate: new Date().toISOString().substring(0, 10)
  };

  constructor(private equipmentService: EquipmentService) {}

  ngOnInit(): void {
    this.loadEquipment();
  }

  loadEquipment(): void {
    this.loading = true;
    this.errorMessage = '';
    this.equipmentService.getAll(this.statusFilter || undefined).subscribe({
      next: (data) => {
        this.equipment = data;
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Could not load equipment. Is the API running?';
        this.loading = false;
        console.error(err);
      }
    });
  }

  onFilterChange(): void {
    this.loadEquipment();
  }

  addEquipment(): void {
    if (!this.newEquipment.name.trim()) return;

    this.equipmentService.create(this.newEquipment).subscribe({
      next: () => {
        this.newEquipment = {
          name: '',
          category: '',
          location: '',
          status: 'Active',
          installedDate: new Date().toISOString().substring(0, 10)
        };
        this.loadEquipment();
      },
      error: (err) => console.error(err)
    });
  }

  deleteEquipment(id: number): void {
    this.equipmentService.delete(id).subscribe({
      next: () => this.loadEquipment(),
      error: (err) => console.error(err)
    });
  }

  statusClass(status: string): string {
    switch (status) {
      case 'Active': return 'status-active';
      case 'Maintenance': return 'status-maintenance';
      case 'Decommissioned': return 'status-decommissioned';
      default: return '';
    }
  }
}
