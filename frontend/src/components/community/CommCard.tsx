import type { CommType } from "../../types/Community";
type CommCardProps = {
  comm: CommType;
}
export function CommCard( { comm }: CommCardProps){
  return (
    <div className="w-full h-full border bg-white p-4 flex flex-col justify-between">
      <h3 className="font-semibold">{comm.title}</h3>
      {comm.type === "Build" && <p>€ {comm.price}</p>}
      {comm.type === "Sticker" && <img className="w-full flex-1 min-h-0 object-contain " src={comm.imageUrl} alt={"sticker"}/>}
    </div>
  )
}