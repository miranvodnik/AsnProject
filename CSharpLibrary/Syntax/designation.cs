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
	// class associated with syntax rule designation
	//

	[DataContract]
	public class	designation : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule designation
		public enum production_kind : ushort	// enumerated production(s) of syntax rule designation
		{
			g_designation_1 = 1,	// simple-designation

		};
		#endregion
		#region production markers associated with the syntax rule designation

		// markers associated with production: designation -> simple-designation

		public enum production_marker_1 : ushort
		{
			m_simple_designation,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule designation

		// Constructor declaration(s) associated with production(s) of syntax rule designation

		//
		// Constructor associated with the following production(s)
		// designation -> simple-designation

		//

		public designation (simple_designation p_simple_designation) : base ((uint) ProductionID._designation_ID, (uint) production_kind.g_designation_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_simple_designation = p_simple_designation;
		}

		public designation () { }

		// Copy constructor

		public designation (designation p_designation) : base (p_designation.id, p_designation.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_designation.appInfo;
			switch ((production_kind) p_designation.kind)
			{
				case production_kind.g_designation_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_simple_designation = (p_designation.m_simple_designation != null) ? new simple_designation (p_designation.m_simple_designation) : null) != null) m_simple_designation.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "designation" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new designation (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_simple_designation?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule designation

		// Content changing function(s) associated with production(s) of syntax rule designation

		//
		// Content changing function associated with following production(s)
		// designation -> simple-designation

		//

		public void change(simple_designation p_simple_designation)
		{
			_init ();
			this.kind = (uint) production_kind.g_designation_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_simple_designation = p_simple_designation;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule designation
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_simple_designation != null) && m_simple_designation.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule designation

		//
		// emit production tree node associated with any production of syntax rule designation
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_designation_1:
					// emit syntax tree node associated with production
					// designation: simple-designation

					s += m_simple_designation.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule designation
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "designation (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_designation_1:
					// emit syntax tree node associated with production
					// designation: simple-designation

					s += m_simple_designation.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule designation

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule designation with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			designation.production_kind kind = (designation.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case designation.production_kind.g_designation_1:
					// traverse syntax tree node associated with production
					// designation: simple-designation

						m_simple_designation.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_simple_designation?.reparent (this);
		}

		//
		// initialize object associated with syntax rule designation
		//

		public void _init ()
		{
			m_simple_designation = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule designation

		// counter of all nodes associated with syntax rule designation
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule designation
		[DataMember (Name = "m_simple_designation")] public simple_designation m_simple_designation { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule designation

		// delegate function (callback) prototype associated with syntax rule designation
		public delegate bool designation_Callback (SyntaxTreeCallbackReason reason, designation.production_kind kind, designation p_designation);

		// event associated with syntax rule designation
		public event designation_Callback designation_Event;

		// event trigger associated with syntax rule designation
		public bool Raise_designation_Event (SyntaxTreeCallbackReason reason, designation.production_kind kind, designation p_designation)
		{
			bool? status = designation_Event?.Invoke (reason, kind, p_designation);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule designation
		//
		// traverse syntax tree node associated with any production of syntax rule designation
		//

		public void Traverse (designation p_designation)
		{
			if (p_designation.isLocked())
				return;
			p_designation.dolock();
			designation.production_kind kind = (designation.production_kind) p_designation.kind;
			p_designation.turn_reset ();
			if (Raise_designation_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_designation))
			switch (kind)
			{
				case designation.production_kind.g_designation_1:
					// traverse syntax tree node associated with production
					// designation: simple-designation

					if (Raise_designation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_designation))
						Traverse (p_designation.m_simple_designation);
					p_designation.turn_inc ();
					Raise_designation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_designation);
				break;
			}
			Raise_designation_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_designation);
			p_designation.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule designation
		//

		public void TraverseCommon (designation p_designation)
		{
			designation.production_kind kind = (designation.production_kind) p_designation.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_designation))
			switch (kind)
			{
				case designation.production_kind.g_designation_1:
					// traverse syntax tree node associated with production
					// designation: simple-designation

						TraverseCommon (p_designation.m_simple_designation);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_designation);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule designation

		//
		// create syntax tree node associated with production
		// designation: simple-designation

		//

		public designation designation_1 (simple_designation p_simple_designation)
		{
			designation p_designation_ref = new designation(p_simple_designation);
			p_simple_designation.parent = p_designation_ref;
			Raise_designation_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, designation.production_kind.g_designation_1, p_designation_ref);
			return p_designation_ref;
		}
		#endregion
	};
}
