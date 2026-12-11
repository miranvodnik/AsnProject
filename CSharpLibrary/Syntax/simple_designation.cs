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
	// class associated with syntax rule simple-designation
	//

	[DataContract]
	public class	simple_designation : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule simple-designation
		public enum production_kind : ushort	// enumerated production(s) of syntax rule simple-designation
		{
			g_simple_designation_1 = 1,	// single-variable-designation

		};
		#endregion
		#region production markers associated with the syntax rule simple-designation

		// markers associated with production: simple-designation -> single-variable-designation

		public enum production_marker_1 : ushort
		{
			m_single_variable_designation,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule simple-designation

		// Constructor declaration(s) associated with production(s) of syntax rule simple-designation

		//
		// Constructor associated with the following production(s)
		// simple-designation -> single-variable-designation

		//

		public simple_designation (single_variable_designation p_single_variable_designation) : base ((uint) ProductionID._simple_designation_ID, (uint) production_kind.g_simple_designation_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_single_variable_designation = p_single_variable_designation;
		}

		public simple_designation () { }

		// Copy constructor

		public simple_designation (simple_designation p_simple_designation) : base (p_simple_designation.id, p_simple_designation.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_simple_designation.appInfo;
			switch ((production_kind) p_simple_designation.kind)
			{
				case production_kind.g_simple_designation_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_single_variable_designation = (p_simple_designation.m_single_variable_designation != null) ? new single_variable_designation (p_simple_designation.m_single_variable_designation) : null) != null) m_single_variable_designation.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "simple_designation" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new simple_designation (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_single_variable_designation?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule simple-designation

		// Content changing function(s) associated with production(s) of syntax rule simple-designation

		//
		// Content changing function associated with following production(s)
		// simple-designation -> single-variable-designation

		//

		public void change(single_variable_designation p_single_variable_designation)
		{
			_init ();
			this.kind = (uint) production_kind.g_simple_designation_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_single_variable_designation = p_single_variable_designation;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule simple-designation
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_single_variable_designation != null) && m_single_variable_designation.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule simple-designation

		//
		// emit production tree node associated with any production of syntax rule simple-designation
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_simple_designation_1:
					// emit syntax tree node associated with production
					// simple-designation: single-variable-designation

					s += m_single_variable_designation.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule simple-designation
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "simple_designation (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_simple_designation_1:
					// emit syntax tree node associated with production
					// simple-designation: single-variable-designation

					s += m_single_variable_designation.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule simple-designation

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule simple-designation with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			simple_designation.production_kind kind = (simple_designation.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case simple_designation.production_kind.g_simple_designation_1:
					// traverse syntax tree node associated with production
					// simple-designation: single-variable-designation

						m_single_variable_designation.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_single_variable_designation?.reparent (this);
		}

		//
		// initialize object associated with syntax rule simple-designation
		//

		public void _init ()
		{
			m_single_variable_designation = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule simple-designation

		// counter of all nodes associated with syntax rule simple-designation
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule simple-designation
		[DataMember (Name = "m_single_variable_designation")] public single_variable_designation m_single_variable_designation { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule simple-designation

		// delegate function (callback) prototype associated with syntax rule simple-designation
		public delegate bool simple_designation_Callback (SyntaxTreeCallbackReason reason, simple_designation.production_kind kind, simple_designation p_simple_designation);

		// event associated with syntax rule simple-designation
		public event simple_designation_Callback simple_designation_Event;

		// event trigger associated with syntax rule simple-designation
		public bool Raise_simple_designation_Event (SyntaxTreeCallbackReason reason, simple_designation.production_kind kind, simple_designation p_simple_designation)
		{
			bool? status = simple_designation_Event?.Invoke (reason, kind, p_simple_designation);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule simple-designation
		//
		// traverse syntax tree node associated with any production of syntax rule simple-designation
		//

		public void Traverse (simple_designation p_simple_designation)
		{
			if (p_simple_designation.isLocked())
				return;
			p_simple_designation.dolock();
			simple_designation.production_kind kind = (simple_designation.production_kind) p_simple_designation.kind;
			p_simple_designation.turn_reset ();
			if (Raise_simple_designation_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_simple_designation))
			switch (kind)
			{
				case simple_designation.production_kind.g_simple_designation_1:
					// traverse syntax tree node associated with production
					// simple-designation: single-variable-designation

					if (Raise_simple_designation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_simple_designation))
						Traverse (p_simple_designation.m_single_variable_designation);
					p_simple_designation.turn_inc ();
					Raise_simple_designation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_simple_designation);
				break;
			}
			Raise_simple_designation_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_simple_designation);
			p_simple_designation.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule simple-designation
		//

		public void TraverseCommon (simple_designation p_simple_designation)
		{
			simple_designation.production_kind kind = (simple_designation.production_kind) p_simple_designation.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_simple_designation))
			switch (kind)
			{
				case simple_designation.production_kind.g_simple_designation_1:
					// traverse syntax tree node associated with production
					// simple-designation: single-variable-designation

						TraverseCommon (p_simple_designation.m_single_variable_designation);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_simple_designation);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule simple-designation

		//
		// create syntax tree node associated with production
		// simple-designation: single-variable-designation

		//

		public simple_designation simple_designation_1 (single_variable_designation p_single_variable_designation)
		{
			simple_designation p_simple_designation_ref = new simple_designation(p_single_variable_designation);
			p_single_variable_designation.parent = p_simple_designation_ref;
			Raise_simple_designation_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, simple_designation.production_kind.g_simple_designation_1, p_simple_designation_ref);
			return p_simple_designation_ref;
		}
		#endregion
	};
}
