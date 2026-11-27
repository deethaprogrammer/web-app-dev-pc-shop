import type { CommType } from "../../types/Community";

type CommCardProps = {
  comm: CommType;
}
export function CommCard( { comm }: CommCardProps){
  return (
    <div className="w-full h-full bg-white">
      <h3>{comm.title}</h3>
      {comm.type === "Build" && <p>{comm.price}</p>}
    </div>
  )
}