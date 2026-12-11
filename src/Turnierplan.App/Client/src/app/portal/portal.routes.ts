import { Routes } from '@angular/router';
import { PortalComponent } from './portal.component';
import { LandingPageComponent } from './pages/landing-page/landing-page.component';
import { AdministrationPageComponent } from './pages/administration-page/administration-page.component';
import { isAdministratorGuard } from './guards/is-administrator';
import { CreateUserComponent } from './pages/create-user/create-user.component';
import { CreateOrganizationComponent } from './pages/create-organization/create-organization.component';
import { ViewOrganizationComponent } from './pages/view-organization/view-organization.component';
import { CreateApiKeyComponent } from './pages/create-api-key/create-api-key.component';
import { CreateTournamentPlannerComponent } from './pages/create-tournament-planner/create-tournament-planner.component';
import { CreateTournamentComponent } from './pages/create-tournament/create-tournament.component';
import { CreateVenueComponent } from './pages/create-venue/create-venue.component';
import { ViewTournamentPlannerComponent } from './pages/view-tournament-planner/view-tournament-planner.component';
import { discardChangesGuard } from '../core/guards/discard-changes.guard';
import { FolderStatisticsComponent } from './pages/folder-statistics/folder-statistics.component';
import { FolderTimetableComponent } from './pages/folder-timetable/folder-timetable.component';
import { ViewTournamentComponent } from './pages/view-tournament/view-tournament.component';
import { ConfigureTournamentComponent } from './pages/configure-tournament/configure-tournament.component';
import { EditMatchPlanComponent } from './pages/edit-match-plan/edit-match-plan.component';
import { ViewVenueComponent } from './pages/view-venue/view-venue.component';
import { UploadImageComponent } from './pages/upload-image/upload-image.component';
import { CreateResourcePlannerComponent } from './pages/create-resource-planner/create-resource-planner.component';
import { ViewResourcePlannerComponent } from './pages/view-resource-planner/view-resource-planner.component';
import { environment } from '../../environments/environment';
import { CreateProjectComponent } from './pages/create-project/create-project.component';

export const portalRoutes: Routes = [
  {
    path: '',
    component: PortalComponent,
    children: [
      {
        path: '',
        component: LandingPageComponent
      },
      {
        path: 'administration',
        component: AdministrationPageComponent,
        canActivate: [isAdministratorGuard()]
      },
      {
        path: 'administration/create/user',
        component: CreateUserComponent,
        canActivate: [isAdministratorGuard()]
      },
      {
        path: 'create/organization',
        component: CreateOrganizationComponent
      },
      {
        path: 'organization/:id',
        component: ViewOrganizationComponent
      },
      {
        path: 'organization/:id/create/api-key',
        component: CreateApiKeyComponent
      },
      {
        path: 'organization/:id/upload/image',
        component: UploadImageComponent
      },
      {
        path: 'organization/:id/create/planning-realm',
        redirectTo: (data): string => {
          return `organization/${data.params['id']}/create/tournament-planner`;
        }
      },
      ...(environment.featureFlags.resourcePlanners
        ? [
            {
              path: 'organization/:id/create/resource-planner',
              component: CreateResourcePlannerComponent
            }
          ]
        : []),
      {
        path: 'organization/:id/create/project',
        component: CreateProjectComponent
      },
      {
        path: 'organization/:id/create/tournament-planner',
        component: CreateTournamentPlannerComponent
      },
      {
        path: 'organization/:id/create/tournament',
        component: CreateTournamentComponent
      },
      {
        path: 'organization/:id/create/venue',
        component: CreateVenueComponent
      },
      {
        path: 'planning-realm/:id',
        redirectTo: (data): string => {
          return `tournament-planner/${data.params['id']}`;
        }
      },
      ...(environment.featureFlags.resourcePlanners
        ? [
            {
              path: 'resource-planner/:id',
              component: ViewResourcePlannerComponent
            }
          ]
        : []),

      {
        path: 'tournament-planner/:id',
        component: ViewTournamentPlannerComponent,
        canDeactivate: [discardChangesGuard]
      },
      {
        path: 'statistics/:id',
        component: FolderStatisticsComponent
      },
      {
        path: 'timetable/:id',
        component: FolderTimetableComponent
      },
      {
        path: 'tournament/:id',
        component: ViewTournamentComponent
      },
      {
        path: 'tournament/:id/configure',
        component: ConfigureTournamentComponent,
        canDeactivate: [discardChangesGuard]
      },
      {
        path: 'tournament/:id/edit-match-plan',
        component: EditMatchPlanComponent,
        canDeactivate: [discardChangesGuard]
      },
      {
        path: 'venue/:id',
        component: ViewVenueComponent,
        canDeactivate: [discardChangesGuard]
      },
      {
        path: '**',
        redirectTo: '/portal'
      }
    ]
  }
];
