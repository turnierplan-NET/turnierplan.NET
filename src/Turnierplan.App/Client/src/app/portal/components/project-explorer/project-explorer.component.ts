import { Component, inject, input, output } from '@angular/core';
import { LocalStorageService } from '../../services/local-storage.service';
import { GetProjectsResponseItem } from '../../../api/models/get-projects-response-item';
import { GetOrganizationsResponseItem } from '../../../api/models/get-organizations-response-item';
import { TurnierplanApi } from '../../../api/turnierplan-api';

@Component({
  imports: [],
  selector: 'tp-project-explorer',
  templateUrl: './project-explorer.component.html'
})
export class ProjectExplorerComponent {
  public readonly organization = input.required<GetOrganizationsResponseItem>();
  public readonly projects = input.required<GetProjectsResponseItem[]>();
  public readonly requestError = output<unknown>();

  private readonly turnierplanApi = inject(TurnierplanApi);
  private readonly localStorageService = inject(LocalStorageService);
}
