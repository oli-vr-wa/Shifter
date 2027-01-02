using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shifter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWorkEventStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BreakEvent_EmployeeProfiles_UserProfileId",
                table: "BreakEvent");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEventHistories_BreakEvent_BreakEventId",
                table: "WorkEventHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEventHistories_WorkEvents_WorkEventId",
                table: "WorkEventHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_AssignedByUserId",
                table: "WorkEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_CreatedByUserId",
                table: "WorkEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_UserProfileId",
                table: "WorkEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEvents_Jobs_JobId",
                table: "WorkEvents");

            migrationBuilder.DropIndex(
                name: "IX_WorkEventHistories_BreakEventId",
                table: "WorkEventHistories");

            migrationBuilder.DropIndex(
                name: "IX_WorkEventHistories_WorkEventId",
                table: "WorkEventHistories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BreakEvent",
                table: "BreakEvent");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "WorkEventHistories");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "WorkEventHistories");

            migrationBuilder.RenameTable(
                name: "BreakEvent",
                newName: "BreakEvents");

            migrationBuilder.RenameIndex(
                name: "IX_BreakEvent_UserProfileId",
                table: "BreakEvents",
                newName: "IX_BreakEvents_UserProfileId");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "WorkEvents",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "WorkEvents",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<DateTime>(
                name: "LockedAt",
                table: "WorkEvents",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LockedByUserId",
                table: "WorkEvents",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Action",
                table: "WorkEventHistories",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Changes",
                table: "WorkEventHistories",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewStatus",
                table: "WorkEventHistories",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousStatus",
                table: "WorkEventHistories",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "WorkEventHistories",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "WorkEventHistories",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Jobs",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Jobs",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "PurchaseOrderNumber",
                table: "Jobs",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Priority",
                table: "Jobs",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Jobs",
                type: "character varying(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_BreakEvents",
                table: "BreakEvents",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_WorkEvents_CompanyId_JobId",
                table: "WorkEvents",
                columns: new[] { "CompanyId", "JobId" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkEvents_CompanyId_Status",
                table: "WorkEvents",
                columns: new[] { "CompanyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkEvents_CompanyId_UserProfileId_ScheduledStartTime_Sched~",
                table: "WorkEvents",
                columns: new[] { "CompanyId", "UserProfileId", "ScheduledStartTime", "ScheduledEndTime" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_WorkEvents_ActualRange",
                table: "WorkEvents",
                sql: "(\"ActualStartTime\" IS NULL OR \"ActualEndTime\" IS NULL OR \"ActualEndTime\" > \"ActualStartTime\")");

            migrationBuilder.AddCheckConstraint(
                name: "CK_WorkEvents_JobRule",
                table: "WorkEvents",
                sql: "((\"Type\" = 'JobTask' AND \"JobId\" IS NOT NULL) OR (\"Type\" = 'StandardShift' AND \"JobId\" IS NULL))");

            migrationBuilder.AddCheckConstraint(
                name: "CK_WorkEvents_LockedMustBeApproved",
                table: "WorkEvents",
                sql: "(\"LockedAt\" IS NULL OR \"Status\" = 'Approved')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_WorkEvents_ScheduledRange",
                table: "WorkEvents",
                sql: "(\"ScheduledStartTime\" IS NULL OR \"ScheduledEndTime\" IS NULL OR \"ScheduledEndTime\" > \"ScheduledStartTime\")");

            migrationBuilder.CreateIndex(
                name: "IX_WorkEventHistories_BreakEventId_ActionPerformedAt",
                table: "WorkEventHistories",
                columns: new[] { "BreakEventId", "ActionPerformedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkEventHistories_CompanyId_ActionPerformedAt",
                table: "WorkEventHistories",
                columns: new[] { "CompanyId", "ActionPerformedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkEventHistories_WorkEventId_ActionPerformedAt",
                table: "WorkEventHistories",
                columns: new[] { "WorkEventId", "ActionPerformedAt" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_WorkEventHistories_OneParentEvent",
                table: "WorkEventHistories",
                sql: "((\"WorkEventId\" IS NOT NULL AND \"BreakEventId\" IS NULL) OR (\"WorkEventId\" IS NULL AND \"BreakEventId\" IS NOT NULL))");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_CompanyId_ClientId",
                table: "Jobs",
                columns: new[] { "CompanyId", "ClientId" });

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_CompanyId_Status",
                table: "Jobs",
                columns: new[] { "CompanyId", "Status" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Jobs_ReceivedBeforeTargetStart",
                table: "Jobs",
                sql: "(\"ReceivedDate\" IS NULL OR \"TargetStartDate\" IS NULL OR \"TargetStartDate\" > \"ReceivedDate\")");

            migrationBuilder.CreateIndex(
                name: "IX_BreakEvents_CompanyId_UserProfileId_StartTime_EndTime",
                table: "BreakEvents",
                columns: new[] { "CompanyId", "UserProfileId", "StartTime", "EndTime" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_BreakEvents_Range",
                table: "BreakEvents",
                sql: "(\"StartTime\" IS NULL OR \"EndTime\" IS NULL OR \"EndTime\" > \"StartTime\")");

            migrationBuilder.AddForeignKey(
                name: "FK_BreakEvents_EmployeeProfiles_UserProfileId",
                table: "BreakEvents",
                column: "UserProfileId",
                principalTable: "EmployeeProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEventHistories_BreakEvents_BreakEventId",
                table: "WorkEventHistories",
                column: "BreakEventId",
                principalTable: "BreakEvents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEventHistories_WorkEvents_WorkEventId",
                table: "WorkEventHistories",
                column: "WorkEventId",
                principalTable: "WorkEvents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_AssignedByUserId",
                table: "WorkEvents",
                column: "AssignedByUserId",
                principalTable: "EmployeeProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_CreatedByUserId",
                table: "WorkEvents",
                column: "CreatedByUserId",
                principalTable: "EmployeeProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_UserProfileId",
                table: "WorkEvents",
                column: "UserProfileId",
                principalTable: "EmployeeProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEvents_Jobs_JobId",
                table: "WorkEvents",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BreakEvents_EmployeeProfiles_UserProfileId",
                table: "BreakEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEventHistories_BreakEvents_BreakEventId",
                table: "WorkEventHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEventHistories_WorkEvents_WorkEventId",
                table: "WorkEventHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_AssignedByUserId",
                table: "WorkEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_CreatedByUserId",
                table: "WorkEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_UserProfileId",
                table: "WorkEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkEvents_Jobs_JobId",
                table: "WorkEvents");

            migrationBuilder.DropIndex(
                name: "IX_WorkEvents_CompanyId_JobId",
                table: "WorkEvents");

            migrationBuilder.DropIndex(
                name: "IX_WorkEvents_CompanyId_Status",
                table: "WorkEvents");

            migrationBuilder.DropIndex(
                name: "IX_WorkEvents_CompanyId_UserProfileId_ScheduledStartTime_Sched~",
                table: "WorkEvents");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WorkEvents_ActualRange",
                table: "WorkEvents");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WorkEvents_JobRule",
                table: "WorkEvents");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WorkEvents_LockedMustBeApproved",
                table: "WorkEvents");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WorkEvents_ScheduledRange",
                table: "WorkEvents");

            migrationBuilder.DropIndex(
                name: "IX_WorkEventHistories_BreakEventId_ActionPerformedAt",
                table: "WorkEventHistories");

            migrationBuilder.DropIndex(
                name: "IX_WorkEventHistories_CompanyId_ActionPerformedAt",
                table: "WorkEventHistories");

            migrationBuilder.DropIndex(
                name: "IX_WorkEventHistories_WorkEventId_ActionPerformedAt",
                table: "WorkEventHistories");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WorkEventHistories_OneParentEvent",
                table: "WorkEventHistories");

            migrationBuilder.DropIndex(
                name: "IX_Jobs_CompanyId_ClientId",
                table: "Jobs");

            migrationBuilder.DropIndex(
                name: "IX_Jobs_CompanyId_Status",
                table: "Jobs");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Jobs_ReceivedBeforeTargetStart",
                table: "Jobs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BreakEvents",
                table: "BreakEvents");

            migrationBuilder.DropIndex(
                name: "IX_BreakEvents_CompanyId_UserProfileId_StartTime_EndTime",
                table: "BreakEvents");

            migrationBuilder.DropCheckConstraint(
                name: "CK_BreakEvents_Range",
                table: "BreakEvents");

            migrationBuilder.DropColumn(
                name: "LockedAt",
                table: "WorkEvents");

            migrationBuilder.DropColumn(
                name: "LockedByUserId",
                table: "WorkEvents");

            migrationBuilder.DropColumn(
                name: "Action",
                table: "WorkEventHistories");

            migrationBuilder.DropColumn(
                name: "Changes",
                table: "WorkEventHistories");

            migrationBuilder.DropColumn(
                name: "NewStatus",
                table: "WorkEventHistories");

            migrationBuilder.DropColumn(
                name: "PreviousStatus",
                table: "WorkEventHistories");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "WorkEventHistories");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "WorkEventHistories");

            migrationBuilder.RenameTable(
                name: "BreakEvents",
                newName: "BreakEvent");

            migrationBuilder.RenameIndex(
                name: "IX_BreakEvents_UserProfileId",
                table: "BreakEvent",
                newName: "IX_BreakEvent_UserProfileId");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "WorkEvents",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "WorkEvents",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "WorkEventHistories",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "WorkEventHistories",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Jobs",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Jobs",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "PurchaseOrderNumber",
                table: "Jobs",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Priority",
                table: "Jobs",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Jobs",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_BreakEvent",
                table: "BreakEvent",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_WorkEventHistories_BreakEventId",
                table: "WorkEventHistories",
                column: "BreakEventId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkEventHistories_WorkEventId",
                table: "WorkEventHistories",
                column: "WorkEventId");

            migrationBuilder.AddForeignKey(
                name: "FK_BreakEvent_EmployeeProfiles_UserProfileId",
                table: "BreakEvent",
                column: "UserProfileId",
                principalTable: "EmployeeProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEventHistories_BreakEvent_BreakEventId",
                table: "WorkEventHistories",
                column: "BreakEventId",
                principalTable: "BreakEvent",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEventHistories_WorkEvents_WorkEventId",
                table: "WorkEventHistories",
                column: "WorkEventId",
                principalTable: "WorkEvents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_AssignedByUserId",
                table: "WorkEvents",
                column: "AssignedByUserId",
                principalTable: "EmployeeProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_CreatedByUserId",
                table: "WorkEvents",
                column: "CreatedByUserId",
                principalTable: "EmployeeProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEvents_EmployeeProfiles_UserProfileId",
                table: "WorkEvents",
                column: "UserProfileId",
                principalTable: "EmployeeProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkEvents_Jobs_JobId",
                table: "WorkEvents",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
