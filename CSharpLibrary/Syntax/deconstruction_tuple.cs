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
	// class associated with syntax rule deconstruction-tuple
	//

	[DataContract]
	public class	deconstruction_tuple : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule deconstruction-tuple
		public enum production_kind : ushort	// enumerated production(s) of syntax rule deconstruction-tuple
		{
			g_deconstruction_tuple_1 = 1,	// '(' deconstruction-element-set ')'

		};
		#endregion
		#region production markers associated with the syntax rule deconstruction-tuple

		// markers associated with production: deconstruction-tuple -> '(' deconstruction-element-set ')'

		public enum production_marker_1 : ushort
		{
			m_deconstruction_element_set,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule deconstruction-tuple

		// Constructor declaration(s) associated with production(s) of syntax rule deconstruction-tuple

		//
		// Constructor associated with the following production(s)
		// deconstruction-tuple -> '(' deconstruction-element-set ')'

		//

		public deconstruction_tuple (SyntaxTreeToken p_token, deconstruction_element_set p_deconstruction_element_set, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._deconstruction_tuple_ID, (uint) production_kind.g_deconstruction_tuple_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_deconstruction_element_set = p_deconstruction_element_set;
			children[2] = m_rrb = p_token_1;
		}

		public deconstruction_tuple () { }

		// Copy constructor

		public deconstruction_tuple (deconstruction_tuple p_deconstruction_tuple) : base (p_deconstruction_tuple.id, p_deconstruction_tuple.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_deconstruction_tuple.appInfo;
			switch ((production_kind) p_deconstruction_tuple.kind)
			{
				case production_kind.g_deconstruction_tuple_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_deconstruction_tuple.m_lrb != null) ? new SyntaxTreeToken (p_deconstruction_tuple.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_deconstruction_element_set = (p_deconstruction_tuple.m_deconstruction_element_set != null) ? new deconstruction_element_set (p_deconstruction_tuple.m_deconstruction_element_set) : null) != null) m_deconstruction_element_set.parent = this;
					if ((children [2] = m_rrb = (p_deconstruction_tuple.m_rrb != null) ? new SyntaxTreeToken (p_deconstruction_tuple.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "deconstruction_tuple" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new deconstruction_tuple (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_deconstruction_element_set?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule deconstruction-tuple

		// Content changing function(s) associated with production(s) of syntax rule deconstruction-tuple

		//
		// Content changing function associated with following production(s)
		// deconstruction-tuple -> '(' deconstruction-element-set ')'

		//

		public void change(SyntaxTreeToken p_token, deconstruction_element_set p_deconstruction_element_set, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_deconstruction_tuple_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_deconstruction_element_set = p_deconstruction_element_set;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule deconstruction-tuple
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_deconstruction_element_set != null) && m_deconstruction_element_set.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule deconstruction-tuple

		//
		// emit production tree node associated with any production of syntax rule deconstruction-tuple
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_deconstruction_tuple_1:
					// emit syntax tree node associated with production
					// deconstruction-tuple: '(' deconstruction-element-set ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_deconstruction_element_set.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule deconstruction-tuple
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "deconstruction_tuple (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_deconstruction_tuple_1:
					// emit syntax tree node associated with production
					// deconstruction-tuple: '(' deconstruction-element-set ')'

					s += "lrb";
					s += ' ';
					s += m_deconstruction_element_set.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule deconstruction-tuple

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-tuple with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			deconstruction_tuple.production_kind kind = (deconstruction_tuple.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case deconstruction_tuple.production_kind.g_deconstruction_tuple_1:
					// traverse syntax tree node associated with production
					// deconstruction-tuple: '(' deconstruction-element-set ')'

						m_lrb.Visit (visitor, appData);
						m_deconstruction_element_set.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_deconstruction_element_set?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule deconstruction-tuple
		//

		public void _init ()
		{
			m_lrb = null;
			m_deconstruction_element_set = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule deconstruction-tuple

		// counter of all nodes associated with syntax rule deconstruction-tuple
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule deconstruction-tuple
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_deconstruction_element_set")] public deconstruction_element_set m_deconstruction_element_set { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule deconstruction-tuple

		// delegate function (callback) prototype associated with syntax rule deconstruction-tuple
		public delegate bool deconstruction_tuple_Callback (SyntaxTreeCallbackReason reason, deconstruction_tuple.production_kind kind, deconstruction_tuple p_deconstruction_tuple);

		// event associated with syntax rule deconstruction-tuple
		public event deconstruction_tuple_Callback deconstruction_tuple_Event;

		// event trigger associated with syntax rule deconstruction-tuple
		public bool Raise_deconstruction_tuple_Event (SyntaxTreeCallbackReason reason, deconstruction_tuple.production_kind kind, deconstruction_tuple p_deconstruction_tuple)
		{
			bool? status = deconstruction_tuple_Event?.Invoke (reason, kind, p_deconstruction_tuple);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule deconstruction-tuple
		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-tuple
		//

		public void Traverse (deconstruction_tuple p_deconstruction_tuple)
		{
			if (p_deconstruction_tuple.isLocked())
				return;
			p_deconstruction_tuple.dolock();
			deconstruction_tuple.production_kind kind = (deconstruction_tuple.production_kind) p_deconstruction_tuple.kind;
			p_deconstruction_tuple.turn_reset ();
			if (Raise_deconstruction_tuple_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_deconstruction_tuple))
			switch (kind)
			{
				case deconstruction_tuple.production_kind.g_deconstruction_tuple_1:
					// traverse syntax tree node associated with production
					// deconstruction-tuple: '(' deconstruction-element-set ')'

					if (Raise_deconstruction_tuple_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_deconstruction_tuple))
						Traverse (p_deconstruction_tuple.m_deconstruction_element_set);
					p_deconstruction_tuple.turn_inc ();
					Raise_deconstruction_tuple_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_deconstruction_tuple);
				break;
			}
			Raise_deconstruction_tuple_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_deconstruction_tuple);
			p_deconstruction_tuple.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-tuple
		//

		public void TraverseCommon (deconstruction_tuple p_deconstruction_tuple)
		{
			deconstruction_tuple.production_kind kind = (deconstruction_tuple.production_kind) p_deconstruction_tuple.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_deconstruction_tuple))
			switch (kind)
			{
				case deconstruction_tuple.production_kind.g_deconstruction_tuple_1:
					// traverse syntax tree node associated with production
					// deconstruction-tuple: '(' deconstruction-element-set ')'

						TraverseCommon (p_deconstruction_tuple.m_lrb);
						TraverseCommon (p_deconstruction_tuple.m_deconstruction_element_set);
						TraverseCommon (p_deconstruction_tuple.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_deconstruction_tuple);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule deconstruction-tuple

		//
		// create syntax tree node associated with production
		// deconstruction-tuple: '(' deconstruction-element-set ')'

		//

		public deconstruction_tuple deconstruction_tuple_1 (SyntaxTreeToken p_token, deconstruction_element_set p_deconstruction_element_set, SyntaxTreeToken p_token_1)
		{
			deconstruction_tuple p_deconstruction_tuple_ref = new deconstruction_tuple(p_token, p_deconstruction_element_set, p_token_1);
			p_token.parent = p_deconstruction_tuple_ref;
			p_deconstruction_element_set.parent = p_deconstruction_tuple_ref;
			p_token_1.parent = p_deconstruction_tuple_ref;
			Raise_deconstruction_tuple_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, deconstruction_tuple.production_kind.g_deconstruction_tuple_1, p_deconstruction_tuple_ref);
			return p_deconstruction_tuple_ref;
		}
		#endregion
	};
}
