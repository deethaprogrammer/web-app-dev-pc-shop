import type {Build} from "../types/Build.ts";
import {baseUrl, errorFromResponse} from "./apiClient.ts";

type BuildDto = {
    id: string;
    userId: string;
    name: string;
    calculatedPrice: number;
}

export async function getCommunityBuilds(): Promise<Build[]> {
    const response = await fetch(`${baseUrl}/api/community/pc-builds`);

    if (!response.ok)
    {
        throw await errorFromResponse(response);
    }

    const dtos: BuildDto[] = await response.json();

    return dtos.map((dto) => ({
        type: "Build",
        id: dto.id,
        title: dto.name,
        price: dto.calculatedPrice,
    }));
}

