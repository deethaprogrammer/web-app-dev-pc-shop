import { useEffect, useState } from "react"
import PcPartList from "../components/create/PcPartList"
import { getComponents } from "../api/components.ts"
import type { ComponentType, PcPart } from "../types/PcPart"

const categories: { type: ComponentType, label: string }[] = [
    { type: "CPU", label: "CPU" },
    { type: "Motherboard", label: "Motherboard" },
    { type: "RAM", label: "RAM" },
    { type: "GPU", label: "GPU" },
    { type: "Storage", label: "Storage" },
    { type: "Cooling", label: "Cooling" },
    { type: "PSU", label: "Power supply" },
    { type: "Case", label: "Case" },
    { type: "NetworkCard", label: "Network card" },
    { type: "Sticker", label: "Stickers" },
]

const priceFormat = new Intl.NumberFormat("nl-NL", { style: "currency", currency: "EUR" })

export default function Create(){
    const [parts, setParts] = useState<PcPart[]>([])
    const [error, setError] = useState<string | null>(null)
    const [selected, setSelected] = useState<Partial<Record<ComponentType, string>>>({})

    function selectPart(part: PcPart){
        setSelected((current) => ({
            ...current,
            [part.componentType]: current[part.componentType] === part.id ? undefined : part.id,
        }))
    }

    useEffect(() => {
        getComponents()
            .then((data) => setParts(data))
            .catch((err: Error) => setError(err.message))
    }, [])

    const totalPrice = parts
        .filter(p => selected[p.componentType] === p.id)
        .reduce((sum, p) => sum + p.currentPrice, 0)

    return(
        <div className="flex items-center justify-center min-h-screen">
            <div className="flex gap-4">
                <div className="w-150 h-150 outline-1">
                    <p>temp image of pc</p>
                </div>

                <div className="flex flex-col gap-2">
                    <div className="w-150 h-150 outline-1 overflow-y-auto">
                        {error && <p>Could not load parts: {error}</p>}
                        {categories.map(({ type, label }) => (
                            <div key={type}>
                                <h2 className="font-bold px-4">{label}</h2>
                                <PcPartList
                                    pcParts={parts.filter(p => p.componentType === type)}
                                    selectedId={selected[type]}
                                    onSelect={selectPart}
                                />
                            </div>
                        ))}
                    </div>

                    <div className="flex justify-end gap-2 px-4 py-2 text-lg font-bold">
                        <span>Total</span>
                        <span>{priceFormat.format(totalPrice)}</span>
                    </div>
                </div>
            </div>
        </div>
    )
}
