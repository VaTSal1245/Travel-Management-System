import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
    {
        path: 'login',
        loadComponent: () =>
            import('./pages/login/login.component').then(m => m.LoginComponent)
    },

    {
        path: '',
        loadComponent: () =>
            import('./layouts/admin-layout/admin-layout.component').then(m => m.AdminLayoutComponent),
        canActivate: [authGuard],
        children: [
            {
                path: 'dashboard',
                loadComponent: () =>
                    import('./pages/dashboard/dashboard.component').then(m => m.DashboardComponent)
            },
            {
                path: 'my-requests',
                loadComponent: () =>
                    import('./pages/my-requests/my-requests.component').then(m => m.MyRequestsComponent),
                canActivate: [roleGuard],
                data: { roles: ['Employee', 'Manager'] }
            },
            {
                path: 'create-request',
                loadComponent: () =>
                    import('./pages/create-request/create-request.component').then(m => m.CreateRequestComponent),
                canActivate: [roleGuard],
                data: { roles: ['Employee', 'Manager'] }
            },
            {
                path: 'create-request/:id',
                loadComponent: () =>
                    import('./pages/create-request/create-request.component').then(m => m.CreateRequestComponent),
                canActivate: [roleGuard],
                data: { roles: ['Employee', 'Manager'] }
            },
            {
                path: 'request-details/:id',
                loadComponent: () =>
                    import('./pages/request-details/request-details.component').then(m => m.RequestDetailsComponent)
            },
            {
                path: 'itinerary/:id',
                loadComponent: () =>
                    import('./pages/itinerary/itinerary.component').then(m => m.ItineraryComponent)
            },
            {
                path: 'expenses/:id',
                loadComponent: () =>
                    import('./pages/expenses/expenses.component').then(m => m.ExpensesComponent),
                canActivate: [roleGuard],
                data: { roles: ['Employee', 'Manager'] }
            },
            {
                path: 'manager-approvals',
                loadComponent: () =>
                    import('./pages/manager-approvals/manager-approvals.component').then(m => m.ManagerApprovalsComponent),
                canActivate: [roleGuard],
                data: { roles: ['Manager'] }
            },
            {
                path: 'finance-approvals',
                loadComponent: () =>
                    import('./pages/finance-approvals/finance-approvals.component').then(m => m.FinanceApprovalsComponent),
                canActivate: [roleGuard],
                data: { roles: ['Finance'] }
            },
            {
                path: 'reimbursements',
                loadComponent: () =>
                    import('./pages/reimbursements/reimbursements.component').then(m => m.ReimbursementsComponent),
                canActivate: [roleGuard],
                data: { roles: ['Finance'] }
            },
            {
                path: 'user-management',
                loadComponent: () =>
                    import('./pages/user-management/user-management.component').then(m => m.UserManagementComponent),
                canActivate: [roleGuard],
                data: { roles: ['Admin'] }
            },
            {
                path: 'department-management',
                loadComponent: () =>
                    import('./pages/department-management/department-management.component').then(m => m.DepartmentManagementComponent),
                canActivate: [roleGuard],
                data: { roles: ['Admin'] }
            },
            {
                path: 'audit-logs',
                loadComponent: () =>
                    import('./pages/audit-logs/audit-logs.component').then(m => m.AuditLogsComponent),
                canActivate: [roleGuard],
                data: { roles: ['Admin'] }
            },
            {
                path: '',
                redirectTo: 'dashboard',
                pathMatch: 'full'
            }
        ]
    },

    {
        path: '**',
        redirectTo: 'login'
    }
];