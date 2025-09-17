using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class seedingdataformdifficultieswalks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("255ac953-87d8-4433-b6e2-ab7ab3d5d5e8"), "Medium" },
                    { new Guid("9972ef67-3598-44b4-9296-a9d25b665255"), "Easy" },
                    { new Guid("c37abd9c-b0d7-4e84-9bf7-09d69fffc758"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("54fa21af-2e4d-4eb5-ad4e-d77680ee11d5"), "NTL", "Northland", "https://en.wikipedia.org/wiki/File:Parua_Bay,_Northland,_New_Zealand,_4th._Dec._2010_-_Flickr_-_PhillipC.jpg" },
                    { new Guid("a31066e8-c9fc-42c7-b0d5-65d5d0e77204"), "AKL", "Auckland", "https://en.wikipedia.org/wiki/Auckland#/media/File:Auckland_skyline_-_May_2024_(2).jpg" },
                    { new Guid("e09836c2-5b32-41df-9c0b-3255b1900da2"), "BOP", "Bay Of Plenty", "https://en.wikipedia.org/wiki/Bay_of_Plenty#/media/File:White_Island_n.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("255ac953-87d8-4433-b6e2-ab7ab3d5d5e8"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("9972ef67-3598-44b4-9296-a9d25b665255"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("c37abd9c-b0d7-4e84-9bf7-09d69fffc758"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("54fa21af-2e4d-4eb5-ad4e-d77680ee11d5"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("a31066e8-c9fc-42c7-b0d5-65d5d0e77204"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("e09836c2-5b32-41df-9c0b-3255b1900da2"));
        }
    }
}
