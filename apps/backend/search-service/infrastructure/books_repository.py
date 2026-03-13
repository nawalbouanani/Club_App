import httpx
from domain.media_item import MediaItem

def search_books(query: str) -> list[MediaItem]:
    url = f"https://www.googleapis.com/books/v1/volumes?q={query}"
    response = httpx.get(url)
    data = response.json()

    results = []
    for item in data.get("items", []):
        info = item.get("volumeInfo", {})

        published_year = None
        published_date = info.get("publishedDate", "")
        if published_date:
            published_year = int(published_date[:4])

        image_links = info.get("imageLinks", {})
        image_url = image_links.get("thumbnail", None)

        results.append(MediaItem(
            id_external=item.get("id", ""),
            title=info.get("title", ""),
            type="book",
            year=published_year,
            description=info.get("description", None),
            image_url=image_url,
        ))
    return results