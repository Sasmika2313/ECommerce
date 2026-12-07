
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Category, CategoryService } from '../../../core/services/category.service';

@Component({
  selector: 'app-category-management',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './category-management.html',
  styleUrl: './category-management.css'
})
export class CategoryManagement implements OnInit {
  categories: Category[] = [];

  categoryName = '';
  description = '';

  selectedCategoryId: number | null = null;
  selectedIsActive = true;

  errorMessage = '';
  successMessage = '';
  isLoading = false;

  constructor(private categoryService: CategoryService) { }

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.categoryService.getAll().subscribe({
      next: (data) => {
        this.categories = data;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load categories. Check whether the API is running.';
        this.isLoading = false;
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
        },
        error: (error) => {
          this.errorMessage = error.error?.message || 'Unable to update category.';
        }
      });
    } else {
      this.categoryService.create(categoryData).subscribe({
        next: () => {
          this.successMessage = 'Category added successfully.';
          this.resetForm();
          this.loadCategories();
        },
        error: (error) => {
          this.errorMessage = error.error?.message || 'Unable to add category.';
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

