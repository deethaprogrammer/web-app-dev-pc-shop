export type ComponentType = "CPU" | "GPU" | "RAM" | "Case" | "Cooling"
  | "Motherboard" | "NetworkCard" | "PSU" | "Storage" | "Sticker"

export type PcPart = {
  id: string
  componentType: ComponentType
  brand: string
  model: string
  currentPrice: number
  imageUrl: string
  description: string
  stockQuantity: number
}