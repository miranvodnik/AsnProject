//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule single-variable-designation
	//

	[DataContract]
	public class	single_variable_designation : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule single-variable-designation
		public enum production_kind : ushort	// enumerated production(s) of syntax rule single-variable-designation
		{
			g_single_variable_designation_1 = 1,	// identifier

		};
		#endregion
		#region production markers associated with the syntax rule single-variable-designation

		// markers associated with production: single-variable-designation -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule single-variable-designation

		// Constructor declaration(s) associated with production(s) of syntax rule single-variable-designation

		//
		// Constructor associated with the following production(s)
		// single-variable-designation -> identifier

		//

		public single_variable_designation (identifier p_identifier) : base ((uint) ProductionID._single_variable_designation_ID, (uint) production_kind.g_single_variable_designation_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		public single_variable_designation () { }

		// Copy constructor

		public single_variable_designation (single_variable_designation p_single_variable_designation) : base (p_single_variable_designation.id, p_single_variable_designation.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_single_variable_designation.appInfo;
			switch ((production_kind) p_single_variable_designation.kind)
			{
				case production_kind.g_single_variable_designation_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_single_variable_designation.m_identifier != null) ? new identifier (p_single_variable_designation.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "single_variable_designation" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new single_variable_designation (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule single-variable-designation

		// Content changing function(s) associated with production(s) of syntax rule single-variable-designation

		//
		// Content changing function associated with following production(s)
		// single-variable-designation -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_single_variable_designation_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule single-variable-designation
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule single-variable-designation

		//
		// emit production tree node associated with any production of syntax rule single-variable-designation
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_single_variable_designation_1:
					// emit syntax tree node associated with production
					// single-variable-designation: identifier

					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule single-variable-designation
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "single_variable_designation (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_single_variable_designation_1:
					// emit syntax tree node associated with production
					// single-variable-designation: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule single-variable-designation

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule single-variable-designation with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			single_variable_designation.production_kind kind = (single_variable_designation.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case single_variable_designation.production_kind.g_single_variable_designation_1:
					// traverse syntax tree node associated with production
					// single-variable-designation: identifier

						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule single-variable-designation
		//

		public void _init ()
		{
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule single-variable-designation

		// counter of all nodes associated with syntax rule single-variable-designation
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule single-variable-designation
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule single-variable-designation

		// delegate function (callback) prototype associated with syntax rule single-variable-designation
		public delegate bool single_variable_designation_Callback (SyntaxTreeCallbackReason reason, single_variable_designation.production_kind kind, single_variable_designation p_single_variable_designation);

		// event associated with syntax rule single-variable-designation
		public event single_variable_designation_Callback single_variable_designation_Event;

		// event trigger associated with syntax rule single-variable-designation
		public bool Raise_single_variable_designation_Event (SyntaxTreeCallbackReason reason, single_variable_designation.production_kind kind, single_variable_designation p_single_variable_designation)
		{
			bool? status = single_variable_designation_Event?.Invoke (reason, kind, p_single_variable_designation);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule single-variable-designation
		//
		// traverse syntax tree node associated with any production of syntax rule single-variable-designation
		//

		public void Traverse (single_variable_designation p_single_variable_designation)
		{
			if (p_single_variable_designation.isLocked())
				return;
			p_single_variable_designation.dolock();
			single_variable_designation.production_kind kind = (single_variable_designation.production_kind) p_single_variable_designation.kind;
			p_single_variable_designation.turn_reset ();
			if (Raise_single_variable_designation_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_single_variable_designation))
			switch (kind)
			{
				case single_variable_designation.production_kind.g_single_variable_designation_1:
					// traverse syntax tree node associated with production
					// single-variable-designation: identifier

					if (Raise_single_variable_designation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_single_variable_designation))
						Traverse (p_single_variable_designation.m_identifier);
					p_single_variable_designation.turn_inc ();
					Raise_single_variable_designation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_single_variable_designation);
				break;
			}
			Raise_single_variable_designation_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_single_variable_designation);
			p_single_variable_designation.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule single-variable-designation
		//

		public void TraverseCommon (single_variable_designation p_single_variable_designation)
		{
			single_variable_designation.production_kind kind = (single_variable_designation.production_kind) p_single_variable_designation.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_single_variable_designation))
			switch (kind)
			{
				case single_variable_designation.production_kind.g_single_variable_designation_1:
					// traverse syntax tree node associated with production
					// single-variable-designation: identifier

						TraverseCommon (p_single_variable_designation.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_single_variable_designation);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule single-variable-designation

		//
		// create syntax tree node associated with production
		// single-variable-designation: identifier

		//

		public single_variable_designation single_variable_designation_1 (identifier p_identifier)
		{
			single_variable_designation p_single_variable_designation_ref = new single_variable_designation(p_identifier);
			p_identifier.parent = p_single_variable_designation_ref;
			Raise_single_variable_designation_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, single_variable_designation.production_kind.g_single_variable_designation_1, p_single_variable_designation_ref);
			return p_single_variable_designation_ref;
		}
		#endregion
	};
}
