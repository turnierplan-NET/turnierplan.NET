import { Component, effect, inject, input, output, Signal, signal } from '@angular/core';
import { LocalStorageService } from '../../services/local-storage.service';
import { GetProjectsResponseItem } from '../../../api/models/get-projects-response-item';
import { GetOrganizationsResponseItem } from '../../../api/models/get-organizations-response-item';
import { TurnierplanApi } from '../../../api/turnierplan-api';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { getTournaments } from '../../../api/fn/tournaments/get-tournaments';
import { map, switchMap, tap } from 'rxjs';
import { GetTournamentsResponseItem } from '../../../api/models/get-tournaments-response-item';
import { LoadingIndicatorComponent } from '../loading-indicator/loading-indicator.component';
import { TooltipIconComponent } from '../tooltip-icon/tooltip-icon.component';
import { TranslateDirective } from '@ngx-translate/core';
import { RouterLink } from '@angular/router';
import { ActionButtonComponent } from '../action-button/action-button.component';
import { IdWidgetComponent } from '../id-widget/id-widget.component';
import { IsActionAllowedDirective } from '../../directives/is-action-allowed.directive';
import { RbacWidgetComponent } from '../rbac-widget/rbac-widget.component';
import { RenameButtonComponent } from '../rename-button/rename-button.component';
import { SmallSpinnerComponent } from '../../../core/components/small-spinner/small-spinner.component';
import { Actions } from '../../../generated/actions';
import { updateProjectName } from '../../../api/fn/projects/update-project-name';
import { NgbDropdown, NgbDropdownItem, NgbDropdownMenu, NgbDropdownToggle } from '@ng-bootstrap/ng-bootstrap';

@Component({
  imports: [
    LoadingIndicatorComponent,
    TooltipIconComponent,
    TranslateDirective,
    RouterLink,
    ActionButtonComponent,
    IdWidgetComponent,
    IsActionAllowedDirective,
    RbacWidgetComponent,
    RenameButtonComponent,
    SmallSpinnerComponent,
    NgbDropdown,
    NgbDropdownToggle,
    NgbDropdownMenu,
    NgbDropdownItem
  ],
  selector: 'tp-project-explorer',
  templateUrl: './project-explorer.component.html'
})
export class ProjectExplorerComponent {
  public readonly organization = input.required<GetOrganizationsResponseItem>();
  public readonly projects = input.required<GetProjectsResponseItem[]>();
  public readonly requestError = output<unknown>();

  protected readonly Actions = Actions;

  protected readonly projects_ = signal<GetProjectsResponseItem[]>([]);
  protected readonly selectedProject = signal<GetProjectsResponseItem | undefined>(undefined);
  protected readonly isLoading = signal<boolean>(false);
  protected readonly isUpdatingProjectName = signal<boolean>(false);
  protected readonly tournaments: Signal<GetTournamentsResponseItem[]>;

  private readonly turnierplanApi = inject(TurnierplanApi);
  private readonly localStorageService = inject(LocalStorageService);

  constructor() {
    effect(() => {
      const projects = this.projects();
      this.projects_.set(projects);

      if (projects.length === 0) {
        this.selectedProject.set(undefined);
      } else {
        const currentId = this.localStorageService.getCurrentProjectId(this.organization().id);
        if (currentId) {
          this.selectedProject.set(projects.find((x) => x.id === currentId));
        } else {
          this.selectedProject.set(projects[0]);
        }
      }
    });

    this.tournaments = toSignal(
      toObservable(this.selectedProject).pipe(
        tap(() => this.isLoading.set(true)),
        switchMap((project) => this.turnierplanApi.invoke(getTournaments, { projectId: project.id })),
        map((response) => response.tournaments),
        tap(() => this.isLoading.set(false))
      )
    );
  }

  protected renameProject(projectId: string, name: string): void {
    this.isUpdatingProjectName.set(true);
    this.turnierplanApi.invoke(updateProjectName, { id: projectId, body: { name: name } }).subscribe({
      next: () => {
        this.projects_.update((projects) => {
          const p = projects.find((x) => x.id === projectId)!;
          p.name = name;
          return projects;
        });
        this.isUpdatingProjectName.set(false);
      },
      error: (error) => this.requestError.emit(error)
    });
  }

  protected switchToProject(project: GetProjectsResponseItem): void {
    this.selectedProject.set(project);
    this.localStorageService.setCurrentProject(this.organization().id, project.id);
  }
}
