import type {Sticker} from "../types/Sticker.ts";
import {baseUrl, errorFromResponse} from "./apiClient.ts";

type StickerDto = {
    id: number;
    componentType: string;
    brand: string;
    model: string;
    currentPrice: number;
    isSellable: boolean;
    stockQuantity: number;
    imageUrl: string;
    description: string;
    releaseYear: number;
    widthMm: number;
    heightMm: number;
}

export async function getCommunitySticker(): Promise<Sticker[]> {
    const response = await fetch(`${baseUrl}/api/community/stickers`);

    if (!response.ok)
    {
        throw await errorFromResponse(response);
    }

    const dtos: StickerDto[] = await response.json();

    return dtos.map((dto) => ({
        type: "Sticker",
        id: dto.id,
        title: `${dto.brand} ${dto.model}`.trim(),
        price: dto.currentPrice,
        imageUrl: dto.imageUrl,
        description: dto.description,
        widthMm: dto.widthMm,
        heightMm: dto.heightMm,
    }));
}
