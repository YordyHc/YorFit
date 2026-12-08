import { HttpRequest } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { describe, expect, it } from 'vitest';
import { handleMockRequest } from './mock-handler';
import { MEMBERS_MOCK } from './members.mock';

describe('handleMockRequest', () => {
  it('mocks GET /api/socios/listado', async () => {
    const response = handleMockRequest(
      new HttpRequest('GET', 'http://localhost:5215/api/socios/listado'),
    );

    expect(response).not.toBeNull();
    if (!response) {
      throw new Error('Expected the socios listing request to be mocked.');
    }

    await expect(firstValueFrom(response)).resolves.toMatchObject({
      status: 200,
      body: MEMBERS_MOCK,
    });
  });
});
