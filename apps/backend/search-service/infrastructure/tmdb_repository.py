import httpx
import os
from domain.media_item import MediaItem

def search_movies(query: str) -> list[MediaItem]:
    url = f"https://api.themoviedb.org/3/search/movie?query={query}&language=es&page=1"
    headers = {
        "accept": "application/json",
        "Authorization": f"Bearer {os.getenv('TMDB_API_KEY')}"
    }
    response = httpx.get(url, headers=headers)
    data = response.json()

    results = []
    for item in data.get("results", []):
        release_year = None
        release_date = item.get("release_date", "")
        if release_date:
            release_year = int(release_date[:4])

        results.append(MediaItem(
            id_external=str(item.get("id", "")),
            title=item.get("title", ""),
            type="movie",
            year=release_year,
            description=item.get("overview", None),
            image_url=f"https://image.tmdb.org/t/p/w500{item.get('poster_path', '')}" if item.get("poster_path") else None,
        ))
    return results