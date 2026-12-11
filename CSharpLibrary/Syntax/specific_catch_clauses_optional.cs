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
	// class associated with syntax rule specific-catch-clauses-optional
	//

	[DataContract]
	public class	specific_catch_clauses_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule specific-catch-clauses-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule specific-catch-clauses-optional
		{
			g_specific_catch_clauses_optional_1 = 1,	// %empty

			g_specific_catch_clauses_optional_2 = 2,	// specific-catch-clauses

		};
		#endregion
		#region production markers associated with the syntax rule specific-catch-clauses-optional

		// markers associated with production: specific-catch-clauses-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: specific-catch-clauses-optional -> specific-catch-clauses

		public enum production_marker_2 : ushort
		{
			m_specific_catch_clauses,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule specific-catch-clauses-optional

		// Constructor declaration(s) associated with production(s) of syntax rule specific-catch-clauses-optional

		//
		// Constructor associated with the following production(s)
		// specific-catch-clauses-optional -> %empty

		//

		public specific_catch_clauses_optional () : base ((uint) ProductionID._specific_catch_clauses_optional_ID, (uint) production_kind.g_specific_catch_clauses_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// specific-catch-clauses-optional -> specific-catch-clauses

		//

		public specific_catch_clauses_optional (specific_catch_clauses p_specific_catch_clauses) : base ((uint) ProductionID._specific_catch_clauses_optional_ID, (uint) production_kind.g_specific_catch_clauses_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_specific_catch_clauses = p_specific_catch_clauses;
		}

		// Copy constructor

		public specific_catch_clauses_optional (specific_catch_clauses_optional p_specific_catch_clauses_optional) : base (p_specific_catch_clauses_optional.id, p_specific_catch_clauses_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_specific_catch_clauses_optional.appInfo;
			switch ((production_kind) p_specific_catch_clauses_optional.kind)
			{
				case production_kind.g_specific_catch_clauses_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_specific_catch_clauses_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_specific_catch_clauses = (p_specific_catch_clauses_optional.m_specific_catch_clauses != null) ? new specific_catch_clauses (p_specific_catch_clauses_optional.m_specific_catch_clauses) : null) != null) m_specific_catch_clauses.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "specific_catch_clauses_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new specific_catch_clauses_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_specific_catch_clauses?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule specific-catch-clauses-optional

		// Content changing function(s) associated with production(s) of syntax rule specific-catch-clauses-optional

		//
		// Content changing function associated with following production(s)
		// specific-catch-clauses-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_specific_catch_clauses_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// specific-catch-clauses-optional -> specific-catch-clauses

		//

		public void change(specific_catch_clauses p_specific_catch_clauses)
		{
			_init ();
			this.kind = (uint) production_kind.g_specific_catch_clauses_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_specific_catch_clauses = p_specific_catch_clauses;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule specific-catch-clauses-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_specific_catch_clauses != null) && m_specific_catch_clauses.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule specific-catch-clauses-optional

		//
		// emit production tree node associated with any production of syntax rule specific-catch-clauses-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_specific_catch_clauses_optional_1:
					// emit syntax tree node associated with production
					// specific-catch-clauses-optional: %empty

				break;
				case production_kind.g_specific_catch_clauses_optional_2:
					// emit syntax tree node associated with production
					// specific-catch-clauses-optional: specific-catch-clauses

					s += m_specific_catch_clauses.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule specific-catch-clauses-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "specific_catch_clauses_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_specific_catch_clauses_optional_1:
					// emit syntax tree node associated with production
					// specific-catch-clauses-optional: %empty

				break;
				case production_kind.g_specific_catch_clauses_optional_2:
					// emit syntax tree node associated with production
					// specific-catch-clauses-optional: specific-catch-clauses

					s += m_specific_catch_clauses.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule specific-catch-clauses-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule specific-catch-clauses-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			specific_catch_clauses_optional.production_kind kind = (specific_catch_clauses_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case specific_catch_clauses_optional.production_kind.g_specific_catch_clauses_optional_1:
					// traverse syntax tree node associated with production
					// specific-catch-clauses-optional: %empty

				break;
				case specific_catch_clauses_optional.production_kind.g_specific_catch_clauses_optional_2:
					// traverse syntax tree node associated with production
					// specific-catch-clauses-optional: specific-catch-clauses

						m_specific_catch_clauses.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_specific_catch_clauses?.reparent (this);
		}

		//
		// initialize object associated with syntax rule specific-catch-clauses-optional
		//

		public void _init ()
		{
			m_specific_catch_clauses = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule specific-catch-clauses-optional

		// counter of all nodes associated with syntax rule specific-catch-clauses-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule specific-catch-clauses-optional
		[DataMember (Name = "m_specific_catch_clauses")] public specific_catch_clauses m_specific_catch_clauses { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule specific-catch-clauses-optional

		// delegate function (callback) prototype associated with syntax rule specific-catch-clauses-optional
		public delegate bool specific_catch_clauses_optional_Callback (SyntaxTreeCallbackReason reason, specific_catch_clauses_optional.production_kind kind, specific_catch_clauses_optional p_specific_catch_clauses_optional);

		// event associated with syntax rule specific-catch-clauses-optional
		public event specific_catch_clauses_optional_Callback specific_catch_clauses_optional_Event;

		// event trigger associated with syntax rule specific-catch-clauses-optional
		public bool Raise_specific_catch_clauses_optional_Event (SyntaxTreeCallbackReason reason, specific_catch_clauses_optional.production_kind kind, specific_catch_clauses_optional p_specific_catch_clauses_optional)
		{
			bool? status = specific_catch_clauses_optional_Event?.Invoke (reason, kind, p_specific_catch_clauses_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule specific-catch-clauses-optional
		//
		// traverse syntax tree node associated with any production of syntax rule specific-catch-clauses-optional
		//

		public void Traverse (specific_catch_clauses_optional p_specific_catch_clauses_optional)
		{
			if (p_specific_catch_clauses_optional.isLocked())
				return;
			p_specific_catch_clauses_optional.dolock();
			specific_catch_clauses_optional.production_kind kind = (specific_catch_clauses_optional.production_kind) p_specific_catch_clauses_optional.kind;
			p_specific_catch_clauses_optional.turn_reset ();
			if (Raise_specific_catch_clauses_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_specific_catch_clauses_optional))
			switch (kind)
			{
				case specific_catch_clauses_optional.production_kind.g_specific_catch_clauses_optional_1:
					// traverse syntax tree node associated with production
					// specific-catch-clauses-optional: %empty

				break;
				case specific_catch_clauses_optional.production_kind.g_specific_catch_clauses_optional_2:
					// traverse syntax tree node associated with production
					// specific-catch-clauses-optional: specific-catch-clauses

					if (Raise_specific_catch_clauses_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_specific_catch_clauses_optional))
						Traverse (p_specific_catch_clauses_optional.m_specific_catch_clauses);
					p_specific_catch_clauses_optional.turn_inc ();
					Raise_specific_catch_clauses_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_specific_catch_clauses_optional);
				break;
			}
			Raise_specific_catch_clauses_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_specific_catch_clauses_optional);
			p_specific_catch_clauses_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule specific-catch-clauses-optional
		//

		public void TraverseCommon (specific_catch_clauses_optional p_specific_catch_clauses_optional)
		{
			specific_catch_clauses_optional.production_kind kind = (specific_catch_clauses_optional.production_kind) p_specific_catch_clauses_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_specific_catch_clauses_optional))
			switch (kind)
			{
				case specific_catch_clauses_optional.production_kind.g_specific_catch_clauses_optional_1:
					// traverse syntax tree node associated with production
					// specific-catch-clauses-optional: %empty

				break;
				case specific_catch_clauses_optional.production_kind.g_specific_catch_clauses_optional_2:
					// traverse syntax tree node associated with production
					// specific-catch-clauses-optional: specific-catch-clauses

						TraverseCommon (p_specific_catch_clauses_optional.m_specific_catch_clauses);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_specific_catch_clauses_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule specific-catch-clauses-optional

		//
		// create syntax tree node associated with production
		// specific-catch-clauses-optional: %empty

		//

		public specific_catch_clauses_optional specific_catch_clauses_optional_1 ()
		{
			specific_catch_clauses_optional p_specific_catch_clauses_optional_ref = new specific_catch_clauses_optional();
			Raise_specific_catch_clauses_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, specific_catch_clauses_optional.production_kind.g_specific_catch_clauses_optional_1, p_specific_catch_clauses_optional_ref);
			return p_specific_catch_clauses_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// specific-catch-clauses-optional: specific-catch-clauses

		//

		public specific_catch_clauses_optional specific_catch_clauses_optional_2 (specific_catch_clauses p_specific_catch_clauses)
		{
			specific_catch_clauses_optional p_specific_catch_clauses_optional_ref = new specific_catch_clauses_optional(p_specific_catch_clauses);
			p_specific_catch_clauses.parent = p_specific_catch_clauses_optional_ref;
			Raise_specific_catch_clauses_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, specific_catch_clauses_optional.production_kind.g_specific_catch_clauses_optional_2, p_specific_catch_clauses_optional_ref);
			return p_specific_catch_clauses_optional_ref;
		}
		#endregion
	};
}
