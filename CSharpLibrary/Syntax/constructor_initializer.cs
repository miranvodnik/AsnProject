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
	// class associated with syntax rule constructor-initializer
	//

	[DataContract]
	public class	constructor_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constructor-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constructor-initializer
		{
			g_constructor_initializer_1 = 1,	// ':' base '(' argument-list-optional ')'

			g_constructor_initializer_2 = 2,	// ':' this '(' argument-list-optional ')'

		};
		#endregion
		#region production markers associated with the syntax rule constructor-initializer

		// markers associated with production: constructor-initializer -> ':' base '(' argument-list-optional ')'

		public enum production_marker_1 : ushort
		{
			m_argument_list_optional,
			final
		};

		// markers associated with production: constructor-initializer -> ':' this '(' argument-list-optional ')'

		public enum production_marker_2 : ushort
		{
			m_argument_list_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constructor-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule constructor-initializer

		//
		// Constructor associated with the following production(s)
		// constructor-initializer -> ':' base '(' argument-list-optional ')'

		// constructor-initializer -> ':' this '(' argument-list-optional ')'

		//

		public constructor_initializer (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_3, int kind) : base ((uint) ProductionID._constructor_initializer_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_constructor_initializer_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
				children[0] = m_colon = p_token;
				children[1] = m_base = p_token_1;
				children[2] = m_lrb = p_token_2;
				children[3] = m_argument_list_optional = p_argument_list_optional;
				children[4] = m_rrb = p_token_3;
				break;
			case production_kind.g_constructor_initializer_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
				children[0] = m_colon = p_token;
				children[1] = m_this = p_token_1;
				children[2] = m_lrb = p_token_2;
				children[3] = m_argument_list_optional = p_argument_list_optional;
				children[4] = m_rrb = p_token_3;
				break;
			default:
				{
					string[] args = new string[] { "constructor_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public constructor_initializer () { }

		// Copy constructor

		public constructor_initializer (constructor_initializer p_constructor_initializer) : base (p_constructor_initializer.id, p_constructor_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constructor_initializer.appInfo;
			switch ((production_kind) p_constructor_initializer.kind)
			{
				case production_kind.g_constructor_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_colon = (p_constructor_initializer.m_colon != null) ? new SyntaxTreeToken (p_constructor_initializer.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_base = (p_constructor_initializer.m_base != null) ? new SyntaxTreeToken (p_constructor_initializer.m_base) : null) != null) m_base.parent = this;
					if ((children [2] = m_lrb = (p_constructor_initializer.m_lrb != null) ? new SyntaxTreeToken (p_constructor_initializer.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [3] = m_argument_list_optional = (p_constructor_initializer.m_argument_list_optional != null) ? new argument_list_optional (p_constructor_initializer.m_argument_list_optional) : null) != null) m_argument_list_optional.parent = this;
					if ((children [4] = m_rrb = (p_constructor_initializer.m_rrb != null) ? new SyntaxTreeToken (p_constructor_initializer.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				case production_kind.g_constructor_initializer_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_colon = (p_constructor_initializer.m_colon != null) ? new SyntaxTreeToken (p_constructor_initializer.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_this = (p_constructor_initializer.m_this != null) ? new SyntaxTreeToken (p_constructor_initializer.m_this) : null) != null) m_this.parent = this;
					if ((children [2] = m_lrb = (p_constructor_initializer.m_lrb != null) ? new SyntaxTreeToken (p_constructor_initializer.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [3] = m_argument_list_optional = (p_constructor_initializer.m_argument_list_optional != null) ? new argument_list_optional (p_constructor_initializer.m_argument_list_optional) : null) != null) m_argument_list_optional.parent = this;
					if ((children [4] = m_rrb = (p_constructor_initializer.m_rrb != null) ? new SyntaxTreeToken (p_constructor_initializer.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constructor_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constructor_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_colon?.Dispose ();
			m_base?.Dispose ();
			m_lrb?.Dispose ();
			m_argument_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_this?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constructor-initializer

		// Content changing function(s) associated with production(s) of syntax rule constructor-initializer

		//
		// Content changing function associated with following production(s)
		// constructor-initializer -> ':' base '(' argument-list-optional ')'

		// constructor-initializer -> ':' this '(' argument-list-optional ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_3, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_constructor_initializer_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
				children [0] = m_colon = p_token;
				children [1] = m_base = p_token_1;
				children [2] = m_lrb = p_token_2;
				children [3] = m_argument_list_optional = p_argument_list_optional;
				children [4] = m_rrb = p_token_3;
				break;
			case production_kind.g_constructor_initializer_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
				children [0] = m_colon = p_token;
				children [1] = m_this = p_token_1;
				children [2] = m_lrb = p_token_2;
				children [3] = m_argument_list_optional = p_argument_list_optional;
				children [4] = m_rrb = p_token_3;
				break;
			default:
				{
					string[] args = new string[] { "constructor_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constructor-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_base != null) && m_base.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_argument_list_optional != null) && m_argument_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_this != null) && m_this.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constructor-initializer

		//
		// emit production tree node associated with any production of syntax rule constructor-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constructor_initializer_1:
					// emit syntax tree node associated with production
					// constructor-initializer: ':' base '(' argument-list-optional ')'

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_base.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_argument_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
				case production_kind.g_constructor_initializer_2:
					// emit syntax tree node associated with production
					// constructor-initializer: ':' this '(' argument-list-optional ')'

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_this.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_argument_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constructor-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constructor_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constructor_initializer_1:
					// emit syntax tree node associated with production
					// constructor-initializer: ':' base '(' argument-list-optional ')'

					s += "colon";
					s += ' ';
					s += "base";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_argument_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
				case production_kind.g_constructor_initializer_2:
					// emit syntax tree node associated with production
					// constructor-initializer: ':' this '(' argument-list-optional ')'

					s += "colon";
					s += ' ';
					s += "this";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_argument_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constructor-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constructor_initializer.production_kind kind = (constructor_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constructor_initializer.production_kind.g_constructor_initializer_1:
					// traverse syntax tree node associated with production
					// constructor-initializer: ':' base '(' argument-list-optional ')'

						m_colon.Visit (visitor, appData);
						m_base.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_argument_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
				case constructor_initializer.production_kind.g_constructor_initializer_2:
					// traverse syntax tree node associated with production
					// constructor-initializer: ':' this '(' argument-list-optional ')'

						m_colon.Visit (visitor, appData);
						m_this.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_argument_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_colon?.reparent (this);
			m_base?.reparent (this);
			m_lrb?.reparent (this);
			m_argument_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_this?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constructor-initializer
		//

		public void _init ()
		{
			m_colon = null;
			m_base = null;
			m_lrb = null;
			m_argument_list_optional = null;
			m_rrb = null;
			m_this = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constructor-initializer

		// counter of all nodes associated with syntax rule constructor-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constructor-initializer
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_base")] public SyntaxTreeToken m_base { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_argument_list_optional")] public argument_list_optional m_argument_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_this")] public SyntaxTreeToken m_this { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constructor-initializer

		// delegate function (callback) prototype associated with syntax rule constructor-initializer
		public delegate bool constructor_initializer_Callback (SyntaxTreeCallbackReason reason, constructor_initializer.production_kind kind, constructor_initializer p_constructor_initializer);

		// event associated with syntax rule constructor-initializer
		public event constructor_initializer_Callback constructor_initializer_Event;

		// event trigger associated with syntax rule constructor-initializer
		public bool Raise_constructor_initializer_Event (SyntaxTreeCallbackReason reason, constructor_initializer.production_kind kind, constructor_initializer p_constructor_initializer)
		{
			bool? status = constructor_initializer_Event?.Invoke (reason, kind, p_constructor_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constructor-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule constructor-initializer
		//

		public void Traverse (constructor_initializer p_constructor_initializer)
		{
			if (p_constructor_initializer.isLocked())
				return;
			p_constructor_initializer.dolock();
			constructor_initializer.production_kind kind = (constructor_initializer.production_kind) p_constructor_initializer.kind;
			p_constructor_initializer.turn_reset ();
			if (Raise_constructor_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constructor_initializer))
			switch (kind)
			{
				case constructor_initializer.production_kind.g_constructor_initializer_1:
					// traverse syntax tree node associated with production
					// constructor-initializer: ':' base '(' argument-list-optional ')'

					if (Raise_constructor_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_initializer))
						Traverse (p_constructor_initializer.m_argument_list_optional);
					p_constructor_initializer.turn_inc ();
					Raise_constructor_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_initializer);
				break;
				case constructor_initializer.production_kind.g_constructor_initializer_2:
					// traverse syntax tree node associated with production
					// constructor-initializer: ':' this '(' argument-list-optional ')'

					if (Raise_constructor_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_initializer))
						Traverse (p_constructor_initializer.m_argument_list_optional);
					p_constructor_initializer.turn_inc ();
					Raise_constructor_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_initializer);
				break;
			}
			Raise_constructor_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constructor_initializer);
			p_constructor_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-initializer
		//

		public void TraverseCommon (constructor_initializer p_constructor_initializer)
		{
			constructor_initializer.production_kind kind = (constructor_initializer.production_kind) p_constructor_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constructor_initializer))
			switch (kind)
			{
				case constructor_initializer.production_kind.g_constructor_initializer_1:
					// traverse syntax tree node associated with production
					// constructor-initializer: ':' base '(' argument-list-optional ')'

						TraverseCommon (p_constructor_initializer.m_colon);
						TraverseCommon (p_constructor_initializer.m_base);
						TraverseCommon (p_constructor_initializer.m_lrb);
						TraverseCommon (p_constructor_initializer.m_argument_list_optional);
						TraverseCommon (p_constructor_initializer.m_rrb);
				break;
				case constructor_initializer.production_kind.g_constructor_initializer_2:
					// traverse syntax tree node associated with production
					// constructor-initializer: ':' this '(' argument-list-optional ')'

						TraverseCommon (p_constructor_initializer.m_colon);
						TraverseCommon (p_constructor_initializer.m_this);
						TraverseCommon (p_constructor_initializer.m_lrb);
						TraverseCommon (p_constructor_initializer.m_argument_list_optional);
						TraverseCommon (p_constructor_initializer.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constructor_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constructor-initializer

		//
		// create syntax tree node associated with production
		// constructor-initializer: ':' base '(' argument-list-optional ')'

		//

		public constructor_initializer constructor_initializer_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_3)
		{
			constructor_initializer p_constructor_initializer_ref = new constructor_initializer(p_token, p_token_1, p_token_2, p_argument_list_optional, p_token_3, 1);
			p_token.parent = p_constructor_initializer_ref;
			p_token_1.parent = p_constructor_initializer_ref;
			p_token_2.parent = p_constructor_initializer_ref;
			p_argument_list_optional.parent = p_constructor_initializer_ref;
			p_token_3.parent = p_constructor_initializer_ref;
			Raise_constructor_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_initializer.production_kind.g_constructor_initializer_1, p_constructor_initializer_ref);
			return p_constructor_initializer_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-initializer: ':' this '(' argument-list-optional ')'

		//

		public constructor_initializer constructor_initializer_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_3)
		{
			constructor_initializer p_constructor_initializer_ref = new constructor_initializer(p_token, p_token_1, p_token_2, p_argument_list_optional, p_token_3, 2);
			p_token.parent = p_constructor_initializer_ref;
			p_token_1.parent = p_constructor_initializer_ref;
			p_token_2.parent = p_constructor_initializer_ref;
			p_argument_list_optional.parent = p_constructor_initializer_ref;
			p_token_3.parent = p_constructor_initializer_ref;
			Raise_constructor_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_initializer.production_kind.g_constructor_initializer_2, p_constructor_initializer_ref);
			return p_constructor_initializer_ref;
		}
		#endregion
	};
}
