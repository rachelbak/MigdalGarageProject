import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { trigger, transition, style, animate } from '@angular/animations';

// Services & Models
import { GarageService } from '../../services/garage.service';
import { Garage } from '../../models/garage.interface';
import { SaveResponse } from '../../models/save-response.interface';

// Material Modules
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

@Component({
  selector: 'app-garage-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatButtonModule,
    MatSelectModule,
    MatFormFieldModule,
    MatInputModule,
    MatCardModule,
    MatIconModule,
    MatProgressBarModule,
    MatSnackBarModule,
    FormsModule,
    ReactiveFormsModule
  ],
  templateUrl: './garage-dashboard.component.html',
  styleUrls: ['./garage-dashboard.component.scss'],
  animations: [
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(10px)' }),
        animate('400ms ease-out', style({ opacity: 1, transform: 'translateY(0)' }))
      ])
    ])
  ]
})
export class GarageDashboardComponent implements OnInit { 
  
  // Table Configuration
  displayedColumns: string[] = ['id', 'misparMosach', 'shemMosach', 'shemYishuv', 'telefon', 'miktzoa'];
  dataSource = new MatTableDataSource<Garage>([]); 
  
  // Signals for Reactive State
  govGarages = signal<Garage[]>([]);
  isLoading = signal<boolean>(false);

  // Form Controls
  selectedGarages = new FormControl<Garage[]>([]);

  constructor(
    private garageService: GarageService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.setupFilterPredicate();
    this.loadInitialData();
  }

  loadInitialData() {
    this.isLoading.set(true);

    // 1. Load Dropdown Data (Gov API)
    this.garageService.getGovGarages().subscribe({
        next: (data) => this.govGarages.set(data),
        error: (err) => {
          console.error('Error loading gov data:', err);
          this.showNotification('שגיאה בטעינת נתוני משרד התחבורה', true);
        }
    });

    // 2. Load Table Data (DB)
    this.refreshTable();
  }

  refreshTable() {
    this.isLoading.set(true);
    this.garageService.getGarages()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (data) => {
          this.dataSource.data = data;
        },
        error: (err) => {
          console.error('Error fetching table data:', err);
          this.showNotification('שגיאה בטעינת נתוני המערכת', true);
        }
      });
  }

  /**
   * Custom filter logic to search across multiple columns (Hebrew support included).
   */
  setupFilterPredicate() {
    this.dataSource.filterPredicate = (data: Garage, filter: string) => {
      const searchStr = (
        data.shemMosach + 
        data.shemYishuv + 
        data.miktzoa + 
        data.misparMosach
      ).toLowerCase();
      
      return searchStr.includes(filter);
    };
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }

  /**
   * Handles the 'Add' button click.
   * Performs client-side validation (Requirement 2.a) to avoid duplicates before sending to server.
   */
  addSelectedGarages() {
    const selected = this.selectedGarages.value;
    if (!selected || selected.length === 0) return;

    // Requirement: Client-side validation
    // Check against current table data
    const currentTableIds = new Set(this.dataSource.data.map(g => g.misparMosach));
    
    const newGaragesToAdd = selected.filter(garage => {
      return !currentTableIds.has(garage.misparMosach);
    });

    // If all selected garages already exist
    if (newGaragesToAdd.length === 0) {
      this.showNotification('⚠️ כל המוסכים שנבחרו כבר קיימים במערכת.', true);
      this.selectedGarages.reset();
      return;
    }

    // Proceed to save only the new ones
    this.isLoading.set(true);
    
    this.garageService.addGarages(newGaragesToAdd)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response: SaveResponse) => {
          if (response.addedCount > 0) {
            this.showNotification(`✅ נוספו ${response.addedCount} מוסכים בהצלחה!`);
            this.refreshTable(); // Refresh to show new data
          } else {
            this.showNotification('לא בוצעו שינויים.', true);
          }
          this.selectedGarages.reset();
        },
        error: (err) => {
          console.error(err);
          this.showNotification('❌ שגיאה בשמירת הנתונים.', true);
        }
      });
  }

  /**
   * Helper to display snackbar messages.
   * @param message The text to display
   * @param isWarning If true, changes style to orange/red
   */
  private showNotification(message: string, isWarning: boolean = false) {
    this.snackBar.open(message, 'סגור', {
      duration: 3000,
      horizontalPosition: 'center',
      verticalPosition: 'top',
      direction: 'rtl', // Ensure snackbar is RTL
      panelClass: isWarning ? ['warning-snack'] : ['success-snack']
    });
  }
}