import type { PcPart } from "../../types/PcPart"
import PcPartCard from "./PcPartCard"

type PcPartListProps = {
    pcParts: PcPart[]
    selectedId?: string
    onSelect: (part: PcPart) => void
}

export default function PcPartList({ pcParts, selectedId, onSelect }: PcPartListProps){
    if (pcParts.length === 0){
        return(
            <>
                <h2>No parts available</h2>
            </>
        )
    }

    return(
        <>
            <div className="flex gap-2 px-4 py-2 overflow-x-scroll
                [&::-webkit-scrollbar]:h-2
                [&::-webkit-scrollbar-track]:mx-4 [&::-webkit-scrollbar-track]:rounded-full [&::-webkit-scrollbar-track]:bg-black/10
                [&::-webkit-scrollbar-thumb]:rounded-full [&::-webkit-scrollbar-thumb]:bg-black/35
                [&::-webkit-scrollbar-thumb:hover]:bg-black/50">
                {pcParts.map((part) => (
                    <PcPartCard
                        key={part.id}
                        part={part}
                        isSelected={part.id === selectedId}
                        onClick={() => onSelect(part)}
                    />
                ))}
            </div>
        </>
    )
}