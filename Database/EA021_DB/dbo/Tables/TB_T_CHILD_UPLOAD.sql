USE [EA021_DB]
GO

/****** Object:  Table [dbo].[TB_T_CHILD_UPLOAD]    Script Date: 14/12/2026 16:31:22 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[TB_T_CHILD_UPLOAD](
	[PROCESS_ID] [bigint] NOT NULL,
	[SEQ_NO] [int] NOT NULL,
	[SYSTEM] [varchar](max) NULL,
	[PART_NO] [varchar](max) NULL,
	[PART_NAME] [varchar](max) NULL,
	[R_PLANT_CD] [varchar](max) NULL,
	[SOURCE_CD] [varchar](max) NULL,
	[PACK_MONTH] [varchar](max) NULL,
	[N_VOLUME] [int] NULL,
	[D1] [int] NULL,
	[D2] [int] NULL,
	[D3] [int] NULL,
	[D4] [int] NULL,
	[D5] [int] NULL,
	[D6] [int] NULL,
	[D7] [int] NULL,
	[D8] [int] NULL,
	[D9] [int] NULL,
	[D10] [int] NULL,
	[D11] [int] NULL,
	[D12] [int] NULL,
	[D13] [int] NULL,
	[D14] [int] NULL,
	[D15] [int] NULL,
	[D16] [int] NULL,
	[D17] [int] NULL,
	[D18] [int] NULL,
	[D19] [int] NULL,
	[D20] [int] NULL,
	[D21] [int] NULL,
	[D22] [int] NULL,
	[D23] [int] NULL,
	[D24] [int] NULL,
	[D25] [int] NULL,
	[D26] [int] NULL,
	[D27] [int] NULL,
	[D28] [int] NULL,
	[D29] [int] NULL,
	[D30] [int] NULL,
	[D31] [int] NULL,
	[CREATED_DT] [datetime] NULL,
	[CREATED_BY] [varchar](20) NULL,
	[CHANGED_DT] [datetime] NULL,
	[CHANGED_BY] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[PROCESS_ID] ASC,
	[SEQ_NO] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


