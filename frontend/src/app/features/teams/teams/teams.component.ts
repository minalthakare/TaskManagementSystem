import { Component, OnInit } from '@angular/core';

import { TeamService }
  from '../../../core/services/team.service';

import { Team }
  from '../../../core/models/team.model';

@Component({
  selector: 'app-teams',
  templateUrl: './teams.component.html',
  styleUrls: ['./teams.component.scss']
})
export class TeamsComponent implements OnInit {

  teams: Team[] = [];

  loading = true;

  errorMessage = '';

  constructor(
    private teamService: TeamService
  ) {}

  ngOnInit(): void {
    this.loadTeams();
  }

  loadTeams(): void {

    this.loading = true;

    this.teamService
      .getTeams()
      .subscribe({

        next: (teams: Team[]) => {
          this.teams = teams;
          this.loading = false;
        },

        error: (error: any) => {

          console.error(
            'Teams loading error:',
            error
          );

          this.errorMessage =
            error?.error?.message ??
            'Unable to load teams.';

          this.loading = false;
        }

      });
  }
}