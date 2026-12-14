import type { ComponentType, PcPart } from "../types/PcPart.ts";
import { baseUrl, errorFromResponse } from "./apiClient.ts";

type PcComponentDto = {
    componentId: string;
    componentType: ComponentType;
    brand: string;
    model: string;
    currentPrice: number;
    isSellable: boolean;
    stockQuantity: number;
    imageUrl: string;
    description: string;
    releaseYear: number;
}

export async function getComponents(type?: ComponentType): Promise<PcPart[]> {
    const query = type ? `?type=${encodeURIComponent(type)}` : "";
    const response = await fetch(`${baseUrl}/api/components${query}`);

    if (!response.ok)
    {
        throw await errorFromResponse(response);
    }

    const dtos: PcComponentDto[] = await response.json();

    return dtos.map((dto) => ({
        id: dto.componentId,
        componentType: dto.componentType,
        brand: dto.brand,
        model: dto.model,
        currentPrice: dto.currentPrice,
        imageUrl: dto.imageUrl,
        description: dto.description,
        stockQuantity: dto.stockQuantity,
    }));
}
