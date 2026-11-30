import type { CommType } from "../../types/Community";
type CommCardProps = {
  comm: CommType;
}
export function CommCard( { comm }: CommCardProps){
  return (
    <div className="w-full h-full border bg-white p-4 flex flex-col justify-between">
      <h3 className="font-semibold">{comm.title}</h3>
      {comm.type === "Build" && <p>€ {comm.price}</p>}
    </div>
  )
}