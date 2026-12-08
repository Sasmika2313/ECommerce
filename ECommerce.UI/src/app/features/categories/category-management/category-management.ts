
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Category, CategoryService } from '../../../core/services/category.service';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-category-management',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './category-management.html',
  styleUrl: './category-management.css'
})
export class CategoryManagement implements OnInit {
  authService = inject(AuthService);

  categories: Category[] = [];

  categoryName = '';
  description = '';

  selectedCategoryId: number | null = null;
  selectedIsActive = true;

  errorMessage = '';
  successMessage = '';
  isLoading = false;

  constructor(
    private categoryService: CategoryService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.cdr.markForCheck();

    this.categoryService.getAll().subscribe({
      next: (data) => {
        this.categories = data;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to load categories. Check whether the API is running.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  saveCategory(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.categoryName.trim()) {
      this.errorMessage = 'Category name is required.';
      return;
    }

    const categoryData = {
      categoryName: this.categoryName.trim(),
      description: this.description.trim()
    };

    if (this.selectedCategoryId !== null) {
      this.categoryService.update(this.selectedCategoryId, {
        ...categoryData,
        isActive: this.selectedIsActive
      }).subscribe({
        next: () => {
          this.successMessage = 'Category updated successfully.';
          this.resetForm();
          this.loadCategories();
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.errorMessage = error.error?.message || 'Unable to update category.';
          this.cdr.markForCheck();
        }
      });
    } else {
      this.categoryService.create(categoryData).subscribe({
        next: () => {
          this.successMessage = 'Category added successfully.';
          this.resetForm();
          this.loadCategories();
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.errorMessage = error.error?.message || 'Unable to add category.';
          this.cdr.markForCheck();
        }
      });
    }
  }

  editCategory(category: Category): void {
    this.selectedCategoryId = category.categoryId;
    this.categoryName = category.categoryName;
    this.description = category.description;
    this.selectedIsActive = category.isActive;

    this.errorMessage = '';
    this.successMessage = '';
  }

  resetForm(): void {
    this.selectedCategoryId = null;
    this.categoryName = '';
    this.description = '';
    this.selectedIsActive = true;
  }
}
