import { Component, OnDestroy, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute, NavigationStart, Router, RouterLink } from '@angular/router';
import { mergeMap, Observable, of, Subject, switchMap, takeUntil, tap, zip } from 'rxjs';

import { NotificationService } from '../../../core/services/notification.service';
import { PageFrameNavigationTab, PageFrameComponent } from '../../components/page-frame/page-frame.component';
import { LoadingState, LoadingStateDirective } from '../../directives/loading-state.directive';
import { TitleService } from '../../services/title.service';
import { Actions } from '../../../generated/actions';
import { AuthorizationService } from '../../../core/services/authorization.service';
import { IsActionAllowedDirective } from '../../directives/is-action-allowed.directive';
import { ActionButtonComponent } from '../../components/action-button/action-button.component';
import { SmallSpinnerComponent } from '../../../core/components/small-spinner/small-spinner.component';
import { RenameButtonComponent } from '../../components/rename-button/rename-button.component';
import { BadgeComponent } from '../../components/badge/badge.component';
import { TranslateDirective, TranslatePipe } from '@ngx-translate/core';
import { LoadingIndicatorComponent } from '../../components/loading-indicator/loading-indicator.component';
import { VenueTileComponent } from '../../components/venue-tile/venue-tile.component';
import { NgClass, AsyncPipe } from '@angular/common';
import { TooltipIconComponent } from '../../components/tooltip-icon/tooltip-icon.component';
import { FormsModule } from '@angular/forms';
import { ApiKeyUsageComponent } from '../../components/api-key-usage/api-key-usage.component';
import { RbacWidgetComponent } from '../../components/rbac-widget/rbac-widget.component';
import { DeleteWidgetComponent } from '../../components/delete-widget/delete-widget.component';
import { TranslateDatePipe } from '../../pipes/translate-date.pipe';
import { IdWidgetComponent } from '../../components/id-widget/id-widget.component';
import { GetOrganizationResponse } from '../../../api/models/get-organization-response';
import { TournamentPlannerHeaderDto } from '../../../api-temporary';
import { ApiKeyDto } from '../../../api-temporary';
import { TurnierplanApi } from '../../../api/turnierplan-api';
import { getOrganization } from '../../../api/fn/organizations/get-organization';
import { getTournamentPlanners } from '../../../api-temporary';
import { setOrganizationName } from '../../../api-temporary';
import { deleteOrganization } from '../../../api-temporary';
import { deleteApiKey } from '../../../api-temporary';
import { setApiKeyStatus } from '../../../api-temporary';
import { getApiKeys } from '../../../api-temporary';
import { E2eDirective } from '../../../core/directives/e2e.directive';
import { ImageManagerComponent } from '../../components/image-manager/image-manager.component';
import { getImages } from '../../../api-temporary';
import { GetImagesEndpointResponse } from '../../../api-temporary';
import { FileSizePipe } from '../../pipes/file-size.pipe';
import { DeleteOffcanvasComponent } from '../../components/delete-offcanvas/delete-offcanvas.component';
import { NgbOffcanvas, NgbOffcanvasRef, NgbTooltip } from '@ng-bootstrap/ng-bootstrap';
import { ApiKeyExtendComponent } from '../../components/api-key-extend/api-key-extend.component';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter } from 'rxjs/operators';
import { ResourcePlannerHeaderDto } from '../../../api-temporary';
import { getResourcePlanners } from '../../../api-temporary';
import { environment } from '../../../../environments/environment';
import { getVenues } from '../../../api/fn/venues/get-venues';
import { GetVenuesResponseItem } from '../../../api/models/get-venues-response-item';
import { ProjectExplorerComponent } from '../../components/project-explorer/project-explorer.component';
import { GetProjectsResponseItem } from '../../../api/models/get-projects-response-item';
import { getProjects } from '../../../api/fn/projects/get-projects';

@Component({
  templateUrl: './view-organization.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  imports: [
    LoadingStateDirective,
    PageFrameComponent,
    IsActionAllowedDirective,
    ActionButtonComponent,
    RouterLink,
    SmallSpinnerComponent,
    RenameButtonComponent,
    BadgeComponent,
    TranslateDirective,
    LoadingIndicatorComponent,
    VenueTileComponent,
    NgClass,
    TooltipIconComponent,
    FormsModule,
    ApiKeyUsageComponent,
    RbacWidgetComponent,
    DeleteWidgetComponent,
    AsyncPipe,
    TranslatePipe,
    TranslateDatePipe,
    IdWidgetComponent,
    E2eDirective,
    ImageManagerComponent,
    FileSizePipe,
    DeleteOffcanvasComponent,
    NgbTooltip,
    ProjectExplorerComponent
  ]
})
export class ViewOrganizationComponent implements OnInit, OnDestroy {
  public static readonly projectsPageId = 7;
  public static readonly imagesPageId = 5;

  private static readonly venuesPageId = 1;
  private static readonly apiKeysPageId = 2;
  private static readonly tournamentPlannersPageId = 4;
  private static readonly resourcePlannersPageId = 6;

  protected readonly Actions = Actions;

  protected loadingState: LoadingState = { isLoading: true };
  protected organization?: GetOrganizationResponse;
  protected projects?: GetProjectsResponseItem[];
  protected venues?: GetVenuesResponseItem[];
  protected tournamentPlanners?: TournamentPlannerHeaderDto[];
  protected resourcePlanners?: ResourcePlannerHeaderDto[];
  protected images?: GetImagesEndpointResponse;
  protected imagesTotalSize?: number;
  protected apiKeys?: ApiKeyDto[];
  protected displayApiKeyUsage?: string;
  protected isLoadingVenues = false;
  protected isLoadingTournamentPlanners = false;
  protected isLoadingResourcePlanners = false;
  protected isLoadingImages = false;
  protected isLoadingApiKeys = false;

  protected isUpdatingName = false;

  protected currentPage = 0;
  protected pages: PageFrameNavigationTab[] = [
    {
      id: ViewOrganizationComponent.projectsPageId,
      title: 'Portal.ViewOrganization.Pages.Projects',
      icon: 'bi-folder2'
    },
    {
      id: 0,
      title: 'Portal.ViewOrganization.Pages.Tournaments',
      icon: 'bi-trophy',
      redirectTo: 7,
      hidden: true
    },
    {
      id: ViewOrganizationComponent.venuesPageId,
      title: 'Portal.ViewOrganization.Pages.Venues',
      icon: 'bi-buildings'
    },
    {
      id: ViewOrganizationComponent.tournamentPlannersPageId,
      title: 'Portal.ViewOrganization.Pages.TournamentPlanners',
      icon: 'bi-ticket-perforated',
      redirectTo: 7,
      hidden: true
    },
    ...(environment.featureFlags.resourcePlanners
      ? [
          {
            id: ViewOrganizationComponent.resourcePlannersPageId,
            title: 'Portal.ViewOrganization.Pages.ResourcePlanners',
            icon: 'bi-file-earmark-spreadsheet'
          }
        ]
      : []),
    {
      id: ViewOrganizationComponent.imagesPageId,
      title: 'Portal.ViewOrganization.Pages.Images',
      icon: 'bi-image'
    },
    {
      id: ViewOrganizationComponent.apiKeysPageId,
      title: 'Portal.ViewOrganization.Pages.ApiKeys',
      icon: 'bi-key'
    },
    {
      id: 3,
      title: 'Portal.ViewOrganization.Pages.Settings',
      icon: 'bi-gear',
      authorization: Actions.PrivilegedWrite
    }
  ];

  private extendApiKeyOffcanvas?: NgbOffcanvasRef;

  private readonly destroyed$ = new Subject<void>();

  constructor(
    protected readonly authorizationService: AuthorizationService,
    private readonly turnierplanApi: TurnierplanApi,
    private readonly route: ActivatedRoute,
    private readonly titleService: TitleService,
    private readonly router: Router,
    private readonly notificationService: NotificationService,
    private readonly offcanvasService: NgbOffcanvas
  ) {
    this.router.events
      .pipe(
        takeUntilDestroyed(),
        filter((event) => event instanceof NavigationStart)
      )
      .subscribe({
        next: () => {
          this.extendApiKeyOffcanvas?.close();
        }
      });
  }

  public ngOnInit(): void {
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
        }),
        mergeMap((organization) => {
          if (!organization) {
            return of([undefined, undefined]);
          }

          return zip(of(organization), this.turnierplanApi.invoke(getProjects, { organizationId: organization.id }));
        })
      )
      .subscribe({
        next: (result) => {
          this.organization = result[0];
          this.projects = result[1].projects;

          this.titleService.setTitleFrom(this.organization);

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

  protected togglePage(number: number): void {
    this.currentPage = number;

    if (!this.organization) {
      return;
    }

    if (number === ViewOrganizationComponent.venuesPageId && !this.venues && !this.isLoadingVenues) {
      // Load venues only when the page is opened
      this.isLoadingVenues = true;
      this.turnierplanApi.invoke(getVenues, { organizationId: this.organization.id }).subscribe({
        next: (response) => {
          this.venues = response.venues;
          this.isLoadingVenues = false;
        },
        error: (error) => {
          this.loadingState = { isLoading: false, error: error };
        }
      });
    }

    if (number === ViewOrganizationComponent.tournamentPlannersPageId && !this.tournamentPlanners && !this.isLoadingTournamentPlanners) {
      // Load tournament planners only when the page is opened
      this.isLoadingTournamentPlanners = true;
      this.turnierplanApi.invoke(getTournamentPlanners, { organizationId: this.organization.id }).subscribe({
        next: (tournamentPlanner: any /* TODO */) => {
          this.tournamentPlanners = tournamentPlanner;
          this.isLoadingTournamentPlanners = false;
        },
        error: (error) => {
          this.loadingState = { isLoading: false, error: error };
        }
      });
    }

    if (number === ViewOrganizationComponent.resourcePlannersPageId && !this.resourcePlanners && !this.isLoadingResourcePlanners) {
      // Load resource planners only when the page is opened
      this.isLoadingResourcePlanners = true;
      this.turnierplanApi.invoke(getResourcePlanners, { organizationId: this.organization.id }).subscribe({
        next: (resourcePlanner: any /* TODO */) => {
          this.resourcePlanners = resourcePlanner;
          this.isLoadingResourcePlanners = false;
        },
        error: (error) => {
          this.loadingState = { isLoading: false, error: error };
        }
      });
    }

    if (number === ViewOrganizationComponent.imagesPageId && !this.images && !this.isLoadingImages) {
      // Load images only when the page is opened
      this.isLoadingImages = true;
      this.turnierplanApi.invoke(getImages, { organizationId: this.organization.id, includeReferences: true }).subscribe({
        next: (images: any /* TODO */) => {
          this.images = images;
          this.imagesTotalSize = images.images.reduce((sum, img) => sum + img.fileSize, 0);
          this.isLoadingImages = false;
        },
        error: (error) => {
          this.loadingState = { isLoading: false, error: error };
        }
      });
    }

    if (number === ViewOrganizationComponent.apiKeysPageId && !this.apiKeys && !this.isLoadingApiKeys) {
      // Load API keys only when the page is opened
      this.loadApiKeys().subscribe({
        error: (error) => {
          this.loadingState = { isLoading: false, error: error };
        }
      });
    }
  }

  protected deleteOrganization(): void {
    if (!this.organization) {
      return;
    }
    this.loadingState = { isLoading: true, error: undefined };
    this.turnierplanApi.invoke(deleteOrganization, { id: this.organization.id }).subscribe({
      next: () => {
        this.notificationService.showNotification(
          'info',
          'Portal.ViewOrganization.DeleteWidget.SuccessToast.Title',
          'Portal.ViewOrganization.DeleteWidget.SuccessToast.Message'
        );
        void this.router.navigate(['..'], { relativeTo: this.route });
      },
      error: (error) => {
        this.loadingState = { isLoading: false, error: error };
      }
    });
  }

  protected renameOrganization(name: string): void {
    if (!this.organization || name === this.organization.name || this.isUpdatingName) {
      return;
    }

    this.isUpdatingName = true;

    this.turnierplanApi.invoke(setOrganizationName, { id: this.organization.id, body: { name: name } }).subscribe({
      next: () => {
        if (this.organization) {
          this.organization.name = name;
          this.titleService.setTitleFrom(this.organization);
        }
        this.isUpdatingName = false;
      },
      error: (error) => {
        this.loadingState = { isLoading: false, error: error };
      }
    });
  }

  protected showExtendApiKeyOffcanvas(apiKey: ApiKeyDto): void {
    this.extendApiKeyOffcanvas = this.offcanvasService.open(ApiKeyExtendComponent, { position: 'end' });

    const component = this.extendApiKeyOffcanvas.componentInstance as ApiKeyExtendComponent;
    component.apiKey = apiKey;

    component.error$.subscribe({
      next: (value) => {
        this.extendApiKeyOffcanvas?.close();
        this.loadingState = { isLoading: false, error: value };
      }
    });

    this.extendApiKeyOffcanvas.hidden.subscribe(() => (this.extendApiKeyOffcanvas = undefined));
    this.extendApiKeyOffcanvas.closed.pipe(switchMap(() => this.loadApiKeys())).subscribe();
  }

  protected deleteApiKey(id: string): void {
    this.turnierplanApi
      .invoke(deleteApiKey, { id: id })
      .pipe(switchMap(() => this.loadApiKeys()))
      .subscribe({
        next: () => {
          this.notificationService.showNotification(
            'info',
            'Portal.ViewOrganization.ApiKeys.Delete.SuccessToast.Title',
            'Portal.ViewOrganization.ApiKeys.Delete.SuccessToast.Message'
          );
        },
        error: (error) => {
          this.loadingState = { isLoading: false, error: error };
        }
      });
  }

  protected setApiKeyActive(apiKey: ApiKeyDto, isActive: boolean): void {
    if (apiKey.isExpired) {
      return;
    }

    this.turnierplanApi
      .invoke(setApiKeyStatus, { id: apiKey.id, body: { isActive: isActive } })
      .pipe(switchMap(() => this.loadApiKeys()))
      .subscribe({
        next: () => {
          if (!isActive) {
            this.displayApiKeyUsage = undefined;
          }
        },
        error: (error) => {
          this.loadingState = { isLoading: false, error: error };
        }
      });
  }

  private loadApiKeys(): Observable<unknown> {
    if (!this.organization) {
      return of({});
    }

    this.isLoadingApiKeys = true;

    return this.turnierplanApi.invoke(getApiKeys, { organizationId: this.organization.id }).pipe(
      tap((apiKeys: any /* TODO */) => {
        this.apiKeys = apiKeys;
        this.isLoadingApiKeys = false;
      })
    );
  }
}
