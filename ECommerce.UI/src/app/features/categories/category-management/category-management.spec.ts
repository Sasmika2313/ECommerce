
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { CategoryManagement } from './category-management';
import { CategoryService } from '../../../core/services/category.service';

describe('CategoryManagement', () => {
  let component: CategoryManagement;
  let fixture: any;
  let categoryService: any;

  const mockCategories = [
    {
      categoryId: 1,
      categoryName: 'Electronics',
      description: 'Electronic products',
      isActive: true
    }
  ];

  beforeEach(async () => {
    categoryService = {
      getAll: vi.fn().mockReturnValue(of(mockCategories)),
      create: vi.fn(),
      update: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [CategoryManagement],
      providers: [
        { provide: CategoryService, useValue: categoryService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CategoryManagement);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load categories when initialized', () => {
    expect(categoryService.getAll).toHaveBeenCalled();
    expect(component.categories).toEqual(mockCategories);
  });

  it('should add a category', () => {
    const newCategory = {
      categoryId: 2,
      categoryName: 'Books',
      description: 'Reading materials',
      isActive: true
    };

    categoryService.create.mockReturnValue(of(newCategory));

    component.categoryName = 'Books';
    component.description = 'Reading materials';

    component.saveCategory();

    expect(categoryService.create).toHaveBeenCalledWith({
      categoryName: 'Books',
      description: 'Reading materials'
    });

    expect(component.successMessage).toBe('Category added successfully.');
  });

  it('should reject an empty category name', () => {
    component.categoryName = '   ';
    component.saveCategory();

    expect(component.errorMessage).toBe('Category name is required.');
    expect(categoryService.create).not.toHaveBeenCalled();
  });

  it('should edit an existing category', () => {
    component.editCategory(mockCategories[0]);

    expect(component.selectedCategoryId).toBe(1);
    expect(component.categoryName).toBe('Electronics');
    expect(component.description).toBe('Electronic products');
    expect(component.selectedIsActive).toBe(true);
  });

  it('should update a category', () => {
    categoryService.update.mockReturnValue(of({
      ...mockCategories[0],
      categoryName: 'Updated Electronics'
    }));

    component.editCategory(mockCategories[0]);
    component.categoryName = 'Updated Electronics';

    component.saveCategory();

    expect(categoryService.update).toHaveBeenCalledWith(1, {
      categoryName: 'Updated Electronics',
      description: 'Electronic products',
      isActive: true
    });

    expect(component.successMessage).toBe('Category updated successfully.');
  });
});
