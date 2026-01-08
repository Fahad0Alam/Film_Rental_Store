using System;
using System.Collections.Generic;

namespace Film_FilmRentalStore_Main.Models;

public partial class FilmText
{
    public int FilmId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }
}
