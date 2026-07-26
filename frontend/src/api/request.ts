import { ApiError } from "./ApiError";

interface ApiErrorResponse {
  message?: string;
  title?: string;
}

export async function handleApiResponse<T>(response: Response): Promise<T> {
  if (response.ok) {
    return response.json() as Promise<T>;
  }

  let message = `Request failed with status ${response.status}`;

  try {
    const errorBody = (await response.json()) as ApiErrorResponse;

    if (errorBody.message) {
      message = errorBody.message;
    } else if (errorBody.title) {
      message = errorBody.title;
    }
  } catch {
    // Response had no usable JSON body.
  }

  throw new ApiError(message, response.status);
}
