export const baseUrl = "http://localhost:5124"

export async function  errorFromResponse(response: Response): Promise<Error> {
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