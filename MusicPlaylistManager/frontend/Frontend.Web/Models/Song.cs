using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Frontend.Web.Models;

//to catch backend's JSON(data in array)
//and add Verification rule 
public class Song
{
    //Required and Range --> are fata annotations: limit the type of the input
    public int Id{get; set;} //Property

    [Display(Name = "Song Title")]
    [Required(ErrorMessage = "{0} Must Be Filled In.")]
    [MaxLength(200)]
    public string Title {get; set;} = string.Empty;

    [Display(Name ="Artist")]
    [Required(ErrorMessage = "{0} Must Be Filled In.")]
    [MaxLength(200)]
    public string Artist {get; set;} = string.Empty;

    [MaxLength(200)]
    public string Album{get; set;} = string.Empty;

    [MaxLength(100)]
    public string Genre {get; set;} = string.Empty;
   
    [Display(Name = "Release Year")]
    [Range(1900, 2100, ErrorMessage = "Release year must be between 1900 and 2100.")]
    public int ReleaseYear { get; set; } = DateTime.Now.Year;
}