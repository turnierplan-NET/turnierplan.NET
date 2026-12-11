import { Component, OnDestroy, ChangeDetectionStrategy } from '@angular/core';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { from, map, of, Subject, switchMap, takeUntil } from 'rxjs';

import { LoadingState, LoadingStateDirective } from '../../directives/loading-state.directive';
import { TitleService } from '../../services/title.service';
import { PageFrameComponent } from '../../components/page-frame/page-frame.component';
import { TranslateDirective, TranslatePipe } from '@ngx-translate/core';
import { NgClass } from '@angular/common';
import { TooltipIconComponent } from '../../components/tooltip-icon/tooltip-icon.component';
import { VisibilitySelectorComponent } from '../../components/visibility-selector/visibility-selector.component';
import { ActionButtonComponent } from '../../components/action-button/action-button.component';
import { E2eDirective } from '../../../core/directives/e2e.directive';
import { GetOrganizationResponse } from '../../../api/models/get-organization-response';
import { TurnierplanApi } from '../../../api/turnierplan-api';
import { GetProjectResponse } from '../../../api/models/get-project-response';
import { Visibility } from '../../../api/models/visibility';
import { getProject } from '../../../api/fn/projects/get-project';
import { getOrganization } from '../../../api/fn/organizations/get-organization';
import { createTournament } from '../../../api-temporary';

@Component({
  templateUrl: './create-tournament.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [
    LoadingStateDirective,
    PageFrameComponent,
    TranslateDirective,
    FormsModule,
    ReactiveFormsModule,
    NgClass,
    TooltipIconComponent,
    VisibilitySelectorComponent,
    ActionButtonComponent,
    TranslatePipe,
    E2eDirective
  ]
})
export class CreateTournamentComponent implements OnDestroy {
  protected loadingState: LoadingState = { isLoading: false };

  protected organization?: GetOrganizationResponse;
  protected project?: GetProjectResponse;
  protected tournamentName = new FormControl('', { nonNullable: true });
  protected visibility: Visibility = Visibility.Public;

  private readonly destroyed$ = new Subject<void>();

  constructor(
    private readonly turnierplanApi: TurnierplanApi,
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly titleService: TitleService
  ) {
    this.route.paramMap
      .pipe(
        takeUntil(this.destroyed$),
        switchMap((params) => {
          const projectId = params.get('id');
          if (projectId === null) {
            this.loadingState = { isLoading: false };
            return of(undefined);
          }
          this.loadingState = { isLoading: true };

          return this.turnierplanApi.invoke(getProject, { id: projectId }).pipe(
            switchMap((projectResponse) => {
              return this.turnierplanApi
                .invoke(getOrganization, { id: projectResponse.organizationId })
                .pipe(map((organizationResponse) => ({ project: projectResponse, organization: organizationResponse })));
            })
          );
        })
      )
      .subscribe({
        next: ({ project, organization }) => {
          this.organization = organization;
          this.project = project;

          this.titleService.setTitleFrom(project);

          this.loadingState = { isLoading: false };
        },
        error: (error) => {
          this.loadingState = { isLoading: false, error: error };
        }
      });
  }

  public ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }

  protected confirmButtonClicked(): void {
    if (this.loadingState.isLoading || !this.organization) {
      return;
    }

    if (!this.tournamentName.valid) {
      return;
    }

    if (this.tournamentName.valid && !this.loadingState.isLoading) {
      this.loadingState = { isLoading: true };

      // TODO: Implement tournament creation
      this.turnierplanApi
        .invoke(createTournament, {
          body: {
            projectId: this.project.id,
            name: this.tournamentName.value,
            visibility: this.visibility
          }
        })
        .pipe(
          // Navigate to the configuration page because that is usually where you would go after creating a tournament
          switchMap((tournament: any /*TODO: remove any*/) =>
            from(this.router.navigate(['../../../../tournament', tournament.id, 'configure'], { relativeTo: this.route }))
          )
        )
        .subscribe({
          next: () => {
            this.loadingState = { isLoading: false };
          },
          error: (error) => {
            this.loadingState = { isLoading: false, error: error };
          }
        });
    }
  }
}
