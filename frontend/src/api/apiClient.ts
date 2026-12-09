export const baseUrl = import.meta.env.VITE_API_URL;

if (!baseUrl) {
  throw new Error(
    "VITE_API_URL is missing. Create web-app-dev-pc-shop/.env and restart the dev server.",
  );
}

export async function errorFromResponse(response: Response): Promise<Error> {
    try {
        const problem: { title?: string} = await response.json();
        if (problem.title) {
            return new Error(problem.title);
        }
    } catch {
        //....
    }
    return new Error(`request failed with status ${response.status}`);
}