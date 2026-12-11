import { Injectable } from '@angular/core';
import { ApplicationsFilter, defaultApplicationsFilter } from '../models/applications-filter';
import { AutoReloadConfig } from '../models/auto-reload-config';

@Injectable({ providedIn: 'root' })
export class LocalStorageService {
  public setNavigationTab(targetId: string, tabIndex: number): void {
    localStorage.setItem(`tp_navigationTab_${targetId}`, `${tabIndex}`);
  }

  public getNavigationTab(targetId: string): number | undefined {
    return this.getValueFromLocalStorage(`tp_navigationTab_${targetId}`, (x) => +x);
  }

  public setCurrentFolder(organizationId: string, folderId: string): void {
    localStorage.setItem(`tp_currentFolder_${organizationId}`, folderId);
  }

  public getCurrentFolderId(organizationId: string): string | undefined {
    return this.getValueFromLocalStorage(`tp_currentFolder_${organizationId}`, (x) => x);
  }

  public setCurrentProject(organizationId: string, projectId: string): void {
    localStorage.setItem(`tp_currentProject_${organizationId}`, projectId);
  }

  public getCurrentProjectId(organizationId: string): string | undefined {
    return this.getValueFromLocalStorage(`tp_currentProject_${organizationId}`, (x) => x);
  }

  public setDisplayAccumulateScore(enable: boolean): void {
    localStorage.setItem('tp_showAccumulatedScore', enable ? 'true' : 'false');
  }

  public isDisplayAccumulateScoreEnabled(): boolean {
    return this.getValueFromLocalStorage('tp_showAccumulatedScore', (x) => x === 'true') ?? false;
  }

  public setDisplayTeamStatistics(enable: boolean): void {
    localStorage.setItem('tp_showTeamStatistics', enable ? 'true' : 'false');
  }

  public isDisplayTeamStatisticsEnabled(): boolean {
    return this.getValueFromLocalStorage('tp_showTeamStatistics', (x) => x === 'true') ?? false;
  }

  public setOpenTournamentInNewTab(enable: boolean): void {
    localStorage.setItem('tp_openTournamentInNewTab', enable ? 'true' : 'false');
  }

  public isOpenTournamentInNewTabEnabled(): boolean {
    return this.getValueFromLocalStorage('tp_openTournamentInNewTab', (x) => x === 'true') ?? true;
  }

  public setTournamentPlannerApplicationsFilter(tournamentPlanner: string, filter: ApplicationsFilter): void {
    localStorage.setItem(`tp_applicationsFilter_${tournamentPlanner}`, JSON.stringify(filter));
  }

  public getTournamentPlannerApplicationsFilter(tournamentPlanner: string): ApplicationsFilter {
    const value = this.getValueFromLocalStorage(`tp_applicationsFilter_${tournamentPlanner}`, (x) => x);

    if (value) {
      return { ...defaultApplicationsFilter, ...(JSON.parse(value) as ApplicationsFilter) };
    }

    return defaultApplicationsFilter;
  }

  public setAddTeamDialogMode(mode: string): void {
    localStorage.setItem('tp_addTeamDialogMode', mode);
  }

  public getAddTeamDialogMode(): string | undefined {
    return this.getValueFromLocalStorage('tp_addTeamDialogMode', (x) => x);
  }

  public setSelectApplicationTeamTournamentPlannerId(organizationId: string, tournamentPlannerId: string): void {
    localStorage.setItem(`tp_selectApplicationTeamTournamentPlannerId_${organizationId}`, tournamentPlannerId);
  }

  public getSelectApplicationTeamTournamentPlannerId(organizationId: string): string | undefined {
    return this.getValueFromLocalStorage(`tp_selectApplicationTeamTournamentPlannerId_${organizationId}`, (x) => x);
  }

  public setColorTheme(theme: string): void {
    localStorage.setItem(`tp_colorTheme`, theme);
  }

  public getColorTheme(): string | undefined {
    return this.getValueFromLocalStorage(`tp_colorTheme`, (x) => x);
  }

  public setAutoReloadConfig(config: AutoReloadConfig): void {
    localStorage.setItem(`tp_autoReloadConfig`, JSON.stringify(config));
  }

  public getAutoReloadConfig(): AutoReloadConfig | undefined {
    return this.getValueFromLocalStorage(`tp_autoReloadConfig`, (x) => JSON.parse(x) as AutoReloadConfig);
  }

  public setIncludeQrCodeOnFullscreenView(value: boolean): void {
    localStorage.setItem(`tp_includeQrCodeOnFullscreenView`, value ? 'true' : 'false');
  }

  public getIncludeQrCodeOnFullscreenView(): boolean {
    return this.getValueFromLocalStorage(`tp_includeQrCodeOnFullscreenView`, (x) => x === 'true') ?? true;
  }

  public setAutoScrollOnFullscreenView(value: boolean): void {
    localStorage.setItem(`tp_autoScrollOnFullscreenView`, value ? 'true' : 'false');
  }

  public getAutoScrollOnFullscreenView(): boolean {
    return this.getValueFromLocalStorage(`tp_autoScrollOnFullscreenView`, (x) => x === 'true') ?? true;
  }

  private getValueFromLocalStorage<T>(key: string, parser: (value: string) => T): T | undefined {
    const value = localStorage.getItem(key);
    return value !== null && value.length > 0 ? parser(value) : undefined;
  }
}
