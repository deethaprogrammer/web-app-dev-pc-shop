import { CommunityList } from "../components/community/CommList"
import CommButton from "../components/community/CommunityButton"

export default function Community(){
    return(
        <>

        <div className=" absolute px-6 py-6 grid w-full max-w-full h-9/10 gap-6 grid-rows-2 ">
            <div className=" relative bg-black/10 border-4 gap-4 rounded-lg overflow-x-auto grid grid-flow-col auto-cols-[calc(33.33%-12px)] border-black/10">
                <CommunityList
                  Comm={[]}
                />
                <CommButton title="See all pc builds" page="/community/pc" />
            </div>
            <div className=" relative bg-black/10 border-4 gap-4 rounded-lg overflow-x-auto grid grid-flow-col auto-cols-[calc(33.33%-12px)] border-black/10">
                <CommunityList
                  Comm={[]}
                />
                <CommButton title="See all stickers" page="/community/sticker" />
            </div>

        </div>
        </>
    )
}