import { Routes } from '@angular/router';
import { authGuard } from '../core/guards/auth-guard';
import { Home } from '../features/home/home';
import { Lists } from '../features/lists/lists';
import { MemberDetailed } from '../features/members/member-detailed/member-detailed';
import { MemberList } from '../features/members/member-list/member-list';
import { Messages } from '../features/messages/messages';
import { TestErrors } from '../features/test-errors/test-errors';
import { NotFound } from '../shared/errors/not-found/not-found';
import { ServerError } from '../shared/errors/server-error/server-error';

export const routes: Routes = [
  { component: Home, path: '' },
  {
    canActivate: [authGuard],
    children: [
      { component: MemberList, path: 'members' },
      { component: MemberDetailed, path: 'members/:id' },
      { component: Lists, path: 'lists' },
      { component: Messages, path: 'messages' },
    ],
    path: '',
    runGuardsAndResolvers: 'always',
  },
  { component: TestErrors, path: 'errors' },
  { component: ServerError, path: 'server-error' },
  { component: NotFound, path: '**' },
];
