from pydantic import BaseModel

class MediaItem(BaseModel):
    id_external: str
    title: str
    type: str
    image_url: str