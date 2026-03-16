import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: 'change-password', loadComponent: () => import('./features/change-password/pages/change-password.component').then(m => m.ChangePasswordComponent) },
  { path: 'enroll-history', loadComponent: () => import('./features/enroll-history/pages/enroll-history.component').then(m => m.EnrollHistoryComponent) },
  { path: 'enroll', loadComponent: () => import('./features/enroll/pages/enroll.component').then(m => m.EnrollComponent) },
  { path: 'index', loadComponent: () => import('./features/index/pages/index.component').then(m => m.IndexComponent) },
  { path: 'my-profile', loadComponent: () => import('./features/my-profile/pages/my-profile.component').then(m => m.MyProfileComponent) },
  { path: 'pincode-verification', loadComponent: () => import('./features/pincode-verification/pages/pincode-verification.component').then(m => m.PincodeVerificationComponent) },
  { path: 'print', loadComponent: () => import('./features/print/pages/print.component').then(m => m.PrintComponent) },
  { path: 'admin/change-password', loadComponent: () => import('./features/admin-change-password/pages/admin-change-password.component').then(m => m.AdminChangePasswordComponent) },
  { path: 'admin/course', loadComponent: () => import('./features/admin-course/pages/admin-course.component').then(m => m.AdminCourseComponent) },
  { path: 'admin/department', loadComponent: () => import('./features/admin-department/pages/admin-department.component').then(m => m.AdminDepartmentComponent) },
  { path: 'admin/edit-course', loadComponent: () => import('./features/admin-edit-course/pages/admin-edit-course.component').then(m => m.AdminEditCourseComponent) },
  { path: 'admin/edit-student-profile', loadComponent: () => import('./features/admin-edit-student-profile/pages/admin-edit-student-profile.component').then(m => m.AdminEditStudentProfileComponent) },
  { path: 'admin/enroll-history', loadComponent: () => import('./features/admin-enroll-history/pages/admin-enroll-history.component').then(m => m.AdminEnrollHistoryComponent) },
  { path: 'admin/index', loadComponent: () => import('./features/admin-index/pages/admin-index.component').then(m => m.AdminIndexComponent) },
  { path: 'admin/level', loadComponent: () => import('./features/admin-level/pages/admin-level.component').then(m => m.AdminLevelComponent) },
  { path: 'admin/manage-students', loadComponent: () => import('./features/admin-manage-students/pages/admin-manage-students.component').then(m => m.AdminManageStudentsComponent) },
  { path: 'admin/print', loadComponent: () => import('./features/admin-print/pages/admin-print.component').then(m => m.AdminPrintComponent) },
  { path: 'admin/semester', loadComponent: () => import('./features/admin-semester/pages/admin-semester.component').then(m => m.AdminSemesterComponent) },
  { path: 'admin/session', loadComponent: () => import('./features/admin-session/pages/admin-session.component').then(m => m.AdminSessionComponent) },
  { path: 'admin/student-registration', loadComponent: () => import('./features/admin-student-registration/pages/admin-student-registration.component').then(m => m.AdminStudentRegistrationComponent) },
  { path: 'admin/user-log', loadComponent: () => import('./features/admin-user-log/pages/admin-user-log.component').then(m => m.AdminUserLogComponent) },
  { path: 'admin/includes/header', loadComponent: () => import('./features/admin-includes-header/pages/admin-includes-header.component').then(m => m.AdminIncludesHeaderComponent) },
  { path: 'includes/header', loadComponent: () => import('./features/includes-header/pages/includes-header.component').then(m => m.IncludesHeaderComponent) },
  { path: '', pathMatch: 'full', redirectTo: 'home' },
  { path: '**', redirectTo: 'home' }
];