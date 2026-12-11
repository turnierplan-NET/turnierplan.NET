import { Component, OnDestroy, ChangeDetectionStrategy } from '@angular/core';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { from, of, Subject, switchMap, takeUntil } from 'rxjs';

import { LoadingState, LoadingStateDirective } from '../../directives/loading-state.directive';
import { TitleService } from '../../services/title.service';
import { PageFrameComponent } from '../../components/page-frame/page-frame.component';
import { TranslateDirective, TranslatePipe } from '@ngx-translate/core';
import { NgClass } from '@angular/common';
import { ActionButtonComponent } from '../../components/action-button/action-button.component';
import { TurnierplanApi } from '../../../api/turnierplan-api';
import { GetOrganizationResponse } from '../../../api/models/get-organization-response';
import { getOrganization } from '../../../api/fn/organizations/get-organization';
import { createProject } from '../../../api/fn/projects/create-project';
import { LocalStorageService } from '../../services/local-storage.service';
import { ViewOrganizationComponent } from '../view-organization/view-organization.component';

@Component({
  templateUrl: './create-project.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [
    LoadingStateDirective,
    PageFrameComponent,
    TranslateDirective,
    FormsModule,
    ReactiveFormsModule,
    NgClass,
    ActionButtonComponent,
    TranslatePipe
  ]
})
export class CreateProjectComponent implements OnDestroy {
  protected loadingState: LoadingState = { isLoading: false };

  protected organization?: GetOrganizationResponse;
  protected projectName = new FormControl('', { nonNullable: true });

  private readonly destroyed$ = new Subject<void>();

  constructor(
    private readonly turnierplanApi: TurnierplanApi,
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly titleService: TitleService,
    private readonly localStorageService: LocalStorageService
  ) {
    this.route.paramMap
      .pipe(
        takeUntil(this.destroyed$),
        switchMap((params) => {
          const organizationId = params.get('id');
          if (organizationId === null) {
            this.loadingState = { isLoading: false };
            return of(undefined);
          }
          this.loadingState = { isLoading: true };
          return this.turnierplanApi.invoke(getOrganization, { id: organizationId });
        })
      )
      .subscribe({
        next: (result) => {
          this.organization = result;
          this.titleService.setTitleFrom(result);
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
    if (this.projectName.valid && !this.loadingState.isLoading && this.organization) {
      this.loadingState = { isLoading: true };
      this.turnierplanApi
        .invoke(createProject, {
          body: {
            organizationId: this.organization.id,
            name: this.projectName.value
          }
        })
        .pipe(
          switchMap((project) => {
            this.localStorageService.setNavigationTab(this.organization.id, ViewOrganizationComponent.projectsPageId);
            this.localStorageService.setCurrentProject(this.organization.id, project.id);
            return from(this.router.navigate(['../../'], { relativeTo: this.route }));
          })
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
