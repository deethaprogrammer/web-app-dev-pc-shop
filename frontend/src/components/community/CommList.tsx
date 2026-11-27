import type { CommType } from "../../types/Community";
import { CommCard } from "./CommCard";

type CommunityList = {
  Comm: CommType[];
}

export function CommunityList({ Comm }: CommunityList)
{
  if (Comm.length === 0) {
    return null;
  }
  return (
    <div className="w-full h-full border bg-white">
      {Comm.map((comm) => (
        <CommCard
          key={comm.id}
          comm={comm}
        />
      ))}
    </div>
  )
}