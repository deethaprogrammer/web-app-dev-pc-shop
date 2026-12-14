import type { PcPart } from "../../types/PcPart"

type PcPartCardProps = {
    part: PcPart
    isSelected: boolean
    onClick: () => void
}

export default function PcPartCard({ part, isSelected, onClick }: PcPartCardProps){
    return(
        <>
            <button
                type="button"
                onClick={onClick}
                aria-pressed={isSelected}
                className={`w-40 shrink-0 p-2 text-left cursor-pointer transition-colors ${
                    isSelected
                        ? "bg-blue-100 outline-2 outline-blue-600"
                        : "outline-1 hover:bg-black/5"
                }`}
            >
                {part.brand} {part.model} – €{part.currentPrice}
            </button>
        </>
    )
}
