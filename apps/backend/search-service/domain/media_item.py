from pydantic import BaseModel
from typing import Optional

class MediaItem(BaseModel):
    id_external: str
    title: str
    type: str
    year: Optional[int] = None
    description: Optional[str] = None
    image_url: Optional[str] = None