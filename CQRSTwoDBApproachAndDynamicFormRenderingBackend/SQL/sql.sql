use DynamicForms;

CREATE TABLE FormsTable
(
    FormId INT IDENTITY(1,1) PRIMARY KEY,

    FormName NVARCHAR(200) NOT NULL,

    FormSchema NVARCHAR(MAX) NOT NULL, -- JSON Schema

    FormType NVARCHAR(50) NULL,

    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    UpdatedAt DATETIME2 NULL,

    IsDeleted BIT NOT NULL DEFAULT 0
);

CREATE TABLE FormInstances
(
    FormNo BIGINT IDENTITY(1,1) PRIMARY KEY,

    UserGuid UNIQUEIDENTIFIER NOT NULL,

    FormGuid UNIQUEIDENTIFIER NOT NULL,

    FormId INT NOT NULL,

    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT UQ_FormInstances_FormGuid
        UNIQUE(FormGuid),

    CONSTRAINT FK_FormInstances_FormsTable
        FOREIGN KEY(FormId)
        REFERENCES FormsTable(FormId)
);

CREATE TABLE FormFieldSubmissions
(
    SubmissionId BIGINT IDENTITY(1,1) PRIMARY KEY,

    FormGuid UNIQUEIDENTIFIER NOT NULL,

    FormField NVARCHAR(200) NOT NULL,

    UserAns NVARCHAR(MAX) NULL,

    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_FormFieldSubmissions_FormInstances
        FOREIGN KEY(FormGuid)
        REFERENCES FormInstances(FormGuid)
);


SELECT *
FROM FormsTable;

INSERT INTO FormsTable
(
    FormName,
    FormSchema,
    FormType
)
VALUES
(
    'Employee Details',
    '{
      "formId": "employeeForm",
      "title": "Employee Details",
      "submitButton": {
        "text": "Save Employee"
      },
      "fields": [
        {
          "id": "empName",
          "type": "text",
          "label": "Employee Name",
          "placeholder": "Enter name",
          "required": true
        },
        {
          "id": "dob",
          "type": "date",
          "label": "Date of Birth",
          "required": true
        },
        {
          "id": "street",
          "type": "text",
          "label": "Street",
          "placeholder": "Enter street address",
          "required": true
        },
        {
          "id": "city",
          "type": "text",
          "label": "City",
          "placeholder": "Enter city",
          "required": true
        },
        {
          "id": "state",
          "type": "text",
          "label": "State",
          "placeholder": "Enter state",
          "required": true
        },
        {
          "id": "country",
          "type": "text",
          "label": "Country",
          "placeholder": "Enter country",
          "required": true
        },
        {
          "id": "zipCode",
          "type": "text",
          "label": "ZIP Code",
          "placeholder": "Enter ZIP/Postal Code",
          "required": true
        },
        {
          "id": "department",
          "type": "select",
          "label": "Department",
          "options": [
            { "label": "IT", "value": "it" },
            { "label": "HR", "value": "hr" },
            { "label": "Finance", "value": "finance" }
          ]
        },
        {
          "id": "joiningDate",
          "type": "date",
          "label": "Joining Date"
        }
      ]
    }',
    'JSON'
);