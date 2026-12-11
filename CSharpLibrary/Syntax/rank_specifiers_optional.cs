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
	// class associated with syntax rule rank-specifiers-optional
	//

	[DataContract]
	public class	rank_specifiers_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule rank-specifiers-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule rank-specifiers-optional
		{
			g_rank_specifiers_optional_1 = 1,	// %empty

			g_rank_specifiers_optional_2 = 2,	// rank-specifiers

		};
		#endregion
		#region production markers associated with the syntax rule rank-specifiers-optional

		// markers associated with production: rank-specifiers-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: rank-specifiers-optional -> rank-specifiers

		public enum production_marker_2 : ushort
		{
			m_rank_specifiers,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule rank-specifiers-optional

		// Constructor declaration(s) associated with production(s) of syntax rule rank-specifiers-optional

		//
		// Constructor associated with the following production(s)
		// rank-specifiers-optional -> %empty

		//

		public rank_specifiers_optional () : base ((uint) ProductionID._rank_specifiers_optional_ID, (uint) production_kind.g_rank_specifiers_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// rank-specifiers-optional -> rank-specifiers

		//

		public rank_specifiers_optional (rank_specifiers p_rank_specifiers) : base ((uint) ProductionID._rank_specifiers_optional_ID, (uint) production_kind.g_rank_specifiers_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_rank_specifiers = p_rank_specifiers;
		}

		// Copy constructor

		public rank_specifiers_optional (rank_specifiers_optional p_rank_specifiers_optional) : base (p_rank_specifiers_optional.id, p_rank_specifiers_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_rank_specifiers_optional.appInfo;
			switch ((production_kind) p_rank_specifiers_optional.kind)
			{
				case production_kind.g_rank_specifiers_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_rank_specifiers_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_rank_specifiers = (p_rank_specifiers_optional.m_rank_specifiers != null) ? new rank_specifiers (p_rank_specifiers_optional.m_rank_specifiers) : null) != null) m_rank_specifiers.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "rank_specifiers_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new rank_specifiers_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_rank_specifiers?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule rank-specifiers-optional

		// Content changing function(s) associated with production(s) of syntax rule rank-specifiers-optional

		//
		// Content changing function associated with following production(s)
		// rank-specifiers-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_rank_specifiers_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// rank-specifiers-optional -> rank-specifiers

		//

		public void change(rank_specifiers p_rank_specifiers)
		{
			_init ();
			this.kind = (uint) production_kind.g_rank_specifiers_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_rank_specifiers = p_rank_specifiers;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule rank-specifiers-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_rank_specifiers != null) && m_rank_specifiers.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule rank-specifiers-optional

		//
		// emit production tree node associated with any production of syntax rule rank-specifiers-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_rank_specifiers_optional_1:
					// emit syntax tree node associated with production
					// rank-specifiers-optional: %empty

				break;
				case production_kind.g_rank_specifiers_optional_2:
					// emit syntax tree node associated with production
					// rank-specifiers-optional: rank-specifiers

					s += m_rank_specifiers.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule rank-specifiers-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "rank_specifiers_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_rank_specifiers_optional_1:
					// emit syntax tree node associated with production
					// rank-specifiers-optional: %empty

				break;
				case production_kind.g_rank_specifiers_optional_2:
					// emit syntax tree node associated with production
					// rank-specifiers-optional: rank-specifiers

					s += m_rank_specifiers.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule rank-specifiers-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule rank-specifiers-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			rank_specifiers_optional.production_kind kind = (rank_specifiers_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case rank_specifiers_optional.production_kind.g_rank_specifiers_optional_1:
					// traverse syntax tree node associated with production
					// rank-specifiers-optional: %empty

				break;
				case rank_specifiers_optional.production_kind.g_rank_specifiers_optional_2:
					// traverse syntax tree node associated with production
					// rank-specifiers-optional: rank-specifiers

						m_rank_specifiers.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_rank_specifiers?.reparent (this);
		}

		//
		// initialize object associated with syntax rule rank-specifiers-optional
		//

		public void _init ()
		{
			m_rank_specifiers = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule rank-specifiers-optional

		// counter of all nodes associated with syntax rule rank-specifiers-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule rank-specifiers-optional
		[DataMember (Name = "m_rank_specifiers")] public rank_specifiers m_rank_specifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule rank-specifiers-optional

		// delegate function (callback) prototype associated with syntax rule rank-specifiers-optional
		public delegate bool rank_specifiers_optional_Callback (SyntaxTreeCallbackReason reason, rank_specifiers_optional.production_kind kind, rank_specifiers_optional p_rank_specifiers_optional);

		// event associated with syntax rule rank-specifiers-optional
		public event rank_specifiers_optional_Callback rank_specifiers_optional_Event;

		// event trigger associated with syntax rule rank-specifiers-optional
		public bool Raise_rank_specifiers_optional_Event (SyntaxTreeCallbackReason reason, rank_specifiers_optional.production_kind kind, rank_specifiers_optional p_rank_specifiers_optional)
		{
			bool? status = rank_specifiers_optional_Event?.Invoke (reason, kind, p_rank_specifiers_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule rank-specifiers-optional
		//
		// traverse syntax tree node associated with any production of syntax rule rank-specifiers-optional
		//

		public void Traverse (rank_specifiers_optional p_rank_specifiers_optional)
		{
			if (p_rank_specifiers_optional.isLocked())
				return;
			p_rank_specifiers_optional.dolock();
			rank_specifiers_optional.production_kind kind = (rank_specifiers_optional.production_kind) p_rank_specifiers_optional.kind;
			p_rank_specifiers_optional.turn_reset ();
			if (Raise_rank_specifiers_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_rank_specifiers_optional))
			switch (kind)
			{
				case rank_specifiers_optional.production_kind.g_rank_specifiers_optional_1:
					// traverse syntax tree node associated with production
					// rank-specifiers-optional: %empty

				break;
				case rank_specifiers_optional.production_kind.g_rank_specifiers_optional_2:
					// traverse syntax tree node associated with production
					// rank-specifiers-optional: rank-specifiers

					if (Raise_rank_specifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_rank_specifiers_optional))
						Traverse (p_rank_specifiers_optional.m_rank_specifiers);
					p_rank_specifiers_optional.turn_inc ();
					Raise_rank_specifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_rank_specifiers_optional);
				break;
			}
			Raise_rank_specifiers_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_rank_specifiers_optional);
			p_rank_specifiers_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule rank-specifiers-optional
		//

		public void TraverseCommon (rank_specifiers_optional p_rank_specifiers_optional)
		{
			rank_specifiers_optional.production_kind kind = (rank_specifiers_optional.production_kind) p_rank_specifiers_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_rank_specifiers_optional))
			switch (kind)
			{
				case rank_specifiers_optional.production_kind.g_rank_specifiers_optional_1:
					// traverse syntax tree node associated with production
					// rank-specifiers-optional: %empty

				break;
				case rank_specifiers_optional.production_kind.g_rank_specifiers_optional_2:
					// traverse syntax tree node associated with production
					// rank-specifiers-optional: rank-specifiers

						TraverseCommon (p_rank_specifiers_optional.m_rank_specifiers);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_rank_specifiers_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule rank-specifiers-optional

		//
		// create syntax tree node associated with production
		// rank-specifiers-optional: %empty

		//

		public rank_specifiers_optional rank_specifiers_optional_1 ()
		{
			rank_specifiers_optional p_rank_specifiers_optional_ref = new rank_specifiers_optional();
			Raise_rank_specifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, rank_specifiers_optional.production_kind.g_rank_specifiers_optional_1, p_rank_specifiers_optional_ref);
			return p_rank_specifiers_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// rank-specifiers-optional: rank-specifiers

		//

		public rank_specifiers_optional rank_specifiers_optional_2 (rank_specifiers p_rank_specifiers)
		{
			rank_specifiers_optional p_rank_specifiers_optional_ref = new rank_specifiers_optional(p_rank_specifiers);
			p_rank_specifiers.parent = p_rank_specifiers_optional_ref;
			Raise_rank_specifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, rank_specifiers_optional.production_kind.g_rank_specifiers_optional_2, p_rank_specifiers_optional_ref);
			return p_rank_specifiers_optional_ref;
		}
		#endregion
	};
}
