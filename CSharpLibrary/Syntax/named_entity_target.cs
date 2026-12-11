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
	// class associated with syntax rule named-entity-target
	//

	[DataContract]
	public class	named_entity_target : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule named-entity-target
		public enum production_kind : ushort	// enumerated production(s) of syntax rule named-entity-target
		{
			g_named_entity_target_1 = 1,	// simple-name

			g_named_entity_target_2 = 2,	// this

			g_named_entity_target_3 = 3,	// base

			g_named_entity_target_4 = 4,	// predefined-type

			g_named_entity_target_5 = 5,	// qualified-alias-member

		};
		#endregion
		#region production markers associated with the syntax rule named-entity-target

		// markers associated with production: named-entity-target -> simple-name

		public enum production_marker_1 : ushort
		{
			m_simple_name,
			final
		};

		// markers associated with production: named-entity-target -> this

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: named-entity-target -> base

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: named-entity-target -> predefined-type

		public enum production_marker_4 : ushort
		{
			m_predefined_type,
			final
		};

		// markers associated with production: named-entity-target -> qualified-alias-member

		public enum production_marker_5 : ushort
		{
			m_qualified_alias_member,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule named-entity-target

		// Constructor declaration(s) associated with production(s) of syntax rule named-entity-target

		//
		// Constructor associated with the following production(s)
		// named-entity-target -> simple-name

		//

		public named_entity_target (simple_name p_simple_name) : base ((uint) ProductionID._named_entity_target_ID, (uint) production_kind.g_named_entity_target_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_simple_name = p_simple_name;
		}

		//
		// Constructor associated with the following production(s)
		// named-entity-target -> this

		// named-entity-target -> base

		//

		public named_entity_target (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._named_entity_target_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_named_entity_target_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_this = p_token;
				break;
			case production_kind.g_named_entity_target_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_base = p_token;
				break;
			default:
				{
					string[] args = new string[] { "named_entity_target" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// named-entity-target -> predefined-type

		//

		public named_entity_target (predefined_type p_predefined_type) : base ((uint) ProductionID._named_entity_target_ID, (uint) production_kind.g_named_entity_target_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_predefined_type = p_predefined_type;
		}

		//
		// Constructor associated with the following production(s)
		// named-entity-target -> qualified-alias-member

		//

		public named_entity_target (qualified_alias_member p_qualified_alias_member) : base ((uint) ProductionID._named_entity_target_ID, (uint) production_kind.g_named_entity_target_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_qualified_alias_member = p_qualified_alias_member;
		}

		public named_entity_target () { }

		// Copy constructor

		public named_entity_target (named_entity_target p_named_entity_target) : base (p_named_entity_target.id, p_named_entity_target.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_named_entity_target.appInfo;
			switch ((production_kind) p_named_entity_target.kind)
			{
				case production_kind.g_named_entity_target_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_simple_name = (p_named_entity_target.m_simple_name != null) ? new simple_name (p_named_entity_target.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				case production_kind.g_named_entity_target_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_this = (p_named_entity_target.m_this != null) ? new SyntaxTreeToken (p_named_entity_target.m_this) : null) != null) m_this.parent = this;
					break;
				case production_kind.g_named_entity_target_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_base = (p_named_entity_target.m_base != null) ? new SyntaxTreeToken (p_named_entity_target.m_base) : null) != null) m_base.parent = this;
					break;
				case production_kind.g_named_entity_target_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_predefined_type = (p_named_entity_target.m_predefined_type != null) ? new predefined_type (p_named_entity_target.m_predefined_type) : null) != null) m_predefined_type.parent = this;
					break;
				case production_kind.g_named_entity_target_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_qualified_alias_member = (p_named_entity_target.m_qualified_alias_member != null) ? new qualified_alias_member (p_named_entity_target.m_qualified_alias_member) : null) != null) m_qualified_alias_member.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "named_entity_target" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new named_entity_target (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_simple_name?.Dispose ();
			m_this?.Dispose ();
			m_base?.Dispose ();
			m_predefined_type?.Dispose ();
			m_qualified_alias_member?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule named-entity-target

		// Content changing function(s) associated with production(s) of syntax rule named-entity-target

		//
		// Content changing function associated with following production(s)
		// named-entity-target -> simple-name

		//

		public void change(simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_named_entity_target_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// named-entity-target -> this

		// named-entity-target -> base

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_named_entity_target_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_this = p_token;
				break;
			case production_kind.g_named_entity_target_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_base = p_token;
				break;
			default:
				{
					string[] args = new string[] { "named_entity_target" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// named-entity-target -> predefined-type

		//

		public void change(predefined_type p_predefined_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_named_entity_target_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_predefined_type = p_predefined_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// named-entity-target -> qualified-alias-member

		//

		public void change(qualified_alias_member p_qualified_alias_member)
		{
			_init ();
			this.kind = (uint) production_kind.g_named_entity_target_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_qualified_alias_member = p_qualified_alias_member;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule named-entity-target
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				(m_this != null) && m_this.checkInclusion (element) ||
				(m_base != null) && m_base.checkInclusion (element) ||
				(m_predefined_type != null) && m_predefined_type.checkInclusion (element) ||
				(m_qualified_alias_member != null) && m_qualified_alias_member.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule named-entity-target

		//
		// emit production tree node associated with any production of syntax rule named-entity-target
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_named_entity_target_1:
					// emit syntax tree node associated with production
					// named-entity-target: simple-name

					s += m_simple_name.Emit (depth - 1);
				break;
				case production_kind.g_named_entity_target_2:
					// emit syntax tree node associated with production
					// named-entity-target: this

					s += m_this.Emit (depth - 1);
				break;
				case production_kind.g_named_entity_target_3:
					// emit syntax tree node associated with production
					// named-entity-target: base

					s += m_base.Emit (depth - 1);
				break;
				case production_kind.g_named_entity_target_4:
					// emit syntax tree node associated with production
					// named-entity-target: predefined-type

					s += m_predefined_type.Emit (depth - 1);
				break;
				case production_kind.g_named_entity_target_5:
					// emit syntax tree node associated with production
					// named-entity-target: qualified-alias-member

					s += m_qualified_alias_member.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule named-entity-target
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "named_entity_target (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_named_entity_target_1:
					// emit syntax tree node associated with production
					// named-entity-target: simple-name

					s += m_simple_name.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_named_entity_target_2:
					// emit syntax tree node associated with production
					// named-entity-target: this

					s += "this";
				break;
				case production_kind.g_named_entity_target_3:
					// emit syntax tree node associated with production
					// named-entity-target: base

					s += "base";
				break;
				case production_kind.g_named_entity_target_4:
					// emit syntax tree node associated with production
					// named-entity-target: predefined-type

					s += m_predefined_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_named_entity_target_5:
					// emit syntax tree node associated with production
					// named-entity-target: qualified-alias-member

					s += m_qualified_alias_member.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule named-entity-target

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule named-entity-target with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			named_entity_target.production_kind kind = (named_entity_target.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case named_entity_target.production_kind.g_named_entity_target_1:
					// traverse syntax tree node associated with production
					// named-entity-target: simple-name

						m_simple_name.Visit (visitor, appData);
				break;
				case named_entity_target.production_kind.g_named_entity_target_2:
					// traverse syntax tree node associated with production
					// named-entity-target: this

						m_this.Visit (visitor, appData);
				break;
				case named_entity_target.production_kind.g_named_entity_target_3:
					// traverse syntax tree node associated with production
					// named-entity-target: base

						m_base.Visit (visitor, appData);
				break;
				case named_entity_target.production_kind.g_named_entity_target_4:
					// traverse syntax tree node associated with production
					// named-entity-target: predefined-type

						m_predefined_type.Visit (visitor, appData);
				break;
				case named_entity_target.production_kind.g_named_entity_target_5:
					// traverse syntax tree node associated with production
					// named-entity-target: qualified-alias-member

						m_qualified_alias_member.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_simple_name?.reparent (this);
			m_this?.reparent (this);
			m_base?.reparent (this);
			m_predefined_type?.reparent (this);
			m_qualified_alias_member?.reparent (this);
		}

		//
		// initialize object associated with syntax rule named-entity-target
		//

		public void _init ()
		{
			m_simple_name = null;
			m_this = null;
			m_base = null;
			m_predefined_type = null;
			m_qualified_alias_member = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule named-entity-target

		// counter of all nodes associated with syntax rule named-entity-target
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule named-entity-target
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		[DataMember (Name = "m_this")] public SyntaxTreeToken m_this { get; private set; }
		[DataMember (Name = "m_base")] public SyntaxTreeToken m_base { get; private set; }
		[DataMember (Name = "m_predefined_type")] public predefined_type m_predefined_type { get; private set; }
		[DataMember (Name = "m_qualified_alias_member")] public qualified_alias_member m_qualified_alias_member { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule named-entity-target

		// delegate function (callback) prototype associated with syntax rule named-entity-target
		public delegate bool named_entity_target_Callback (SyntaxTreeCallbackReason reason, named_entity_target.production_kind kind, named_entity_target p_named_entity_target);

		// event associated with syntax rule named-entity-target
		public event named_entity_target_Callback named_entity_target_Event;

		// event trigger associated with syntax rule named-entity-target
		public bool Raise_named_entity_target_Event (SyntaxTreeCallbackReason reason, named_entity_target.production_kind kind, named_entity_target p_named_entity_target)
		{
			bool? status = named_entity_target_Event?.Invoke (reason, kind, p_named_entity_target);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule named-entity-target
		//
		// traverse syntax tree node associated with any production of syntax rule named-entity-target
		//

		public void Traverse (named_entity_target p_named_entity_target)
		{
			if (p_named_entity_target.isLocked())
				return;
			p_named_entity_target.dolock();
			named_entity_target.production_kind kind = (named_entity_target.production_kind) p_named_entity_target.kind;
			p_named_entity_target.turn_reset ();
			if (Raise_named_entity_target_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_named_entity_target))
			switch (kind)
			{
				case named_entity_target.production_kind.g_named_entity_target_1:
					// traverse syntax tree node associated with production
					// named-entity-target: simple-name

					if (Raise_named_entity_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity_target))
						Traverse (p_named_entity_target.m_simple_name);
					p_named_entity_target.turn_inc ();
					Raise_named_entity_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity_target);
				break;
				case named_entity_target.production_kind.g_named_entity_target_2:
					// traverse syntax tree node associated with production
					// named-entity-target: this

				break;
				case named_entity_target.production_kind.g_named_entity_target_3:
					// traverse syntax tree node associated with production
					// named-entity-target: base

				break;
				case named_entity_target.production_kind.g_named_entity_target_4:
					// traverse syntax tree node associated with production
					// named-entity-target: predefined-type

					if (Raise_named_entity_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity_target))
						Traverse (p_named_entity_target.m_predefined_type);
					p_named_entity_target.turn_inc ();
					Raise_named_entity_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity_target);
				break;
				case named_entity_target.production_kind.g_named_entity_target_5:
					// traverse syntax tree node associated with production
					// named-entity-target: qualified-alias-member

					if (Raise_named_entity_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity_target))
						Traverse (p_named_entity_target.m_qualified_alias_member);
					p_named_entity_target.turn_inc ();
					Raise_named_entity_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_entity_target);
				break;
			}
			Raise_named_entity_target_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_named_entity_target);
			p_named_entity_target.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule named-entity-target
		//

		public void TraverseCommon (named_entity_target p_named_entity_target)
		{
			named_entity_target.production_kind kind = (named_entity_target.production_kind) p_named_entity_target.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_named_entity_target))
			switch (kind)
			{
				case named_entity_target.production_kind.g_named_entity_target_1:
					// traverse syntax tree node associated with production
					// named-entity-target: simple-name

						TraverseCommon (p_named_entity_target.m_simple_name);
				break;
				case named_entity_target.production_kind.g_named_entity_target_2:
					// traverse syntax tree node associated with production
					// named-entity-target: this

						TraverseCommon (p_named_entity_target.m_this);
				break;
				case named_entity_target.production_kind.g_named_entity_target_3:
					// traverse syntax tree node associated with production
					// named-entity-target: base

						TraverseCommon (p_named_entity_target.m_base);
				break;
				case named_entity_target.production_kind.g_named_entity_target_4:
					// traverse syntax tree node associated with production
					// named-entity-target: predefined-type

						TraverseCommon (p_named_entity_target.m_predefined_type);
				break;
				case named_entity_target.production_kind.g_named_entity_target_5:
					// traverse syntax tree node associated with production
					// named-entity-target: qualified-alias-member

						TraverseCommon (p_named_entity_target.m_qualified_alias_member);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_named_entity_target);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule named-entity-target

		//
		// create syntax tree node associated with production
		// named-entity-target: simple-name

		//

		public named_entity_target named_entity_target_1 (simple_name p_simple_name)
		{
			named_entity_target p_named_entity_target_ref = new named_entity_target(p_simple_name);
			p_simple_name.parent = p_named_entity_target_ref;
			Raise_named_entity_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_entity_target.production_kind.g_named_entity_target_1, p_named_entity_target_ref);
			return p_named_entity_target_ref;
		}

		//
		// create syntax tree node associated with production
		// named-entity-target: this

		//

		public named_entity_target named_entity_target_2 (SyntaxTreeToken p_token)
		{
			named_entity_target p_named_entity_target_ref = new named_entity_target(p_token, 2);
			p_token.parent = p_named_entity_target_ref;
			Raise_named_entity_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_entity_target.production_kind.g_named_entity_target_2, p_named_entity_target_ref);
			return p_named_entity_target_ref;
		}

		//
		// create syntax tree node associated with production
		// named-entity-target: base

		//

		public named_entity_target named_entity_target_3 (SyntaxTreeToken p_token)
		{
			named_entity_target p_named_entity_target_ref = new named_entity_target(p_token, 3);
			p_token.parent = p_named_entity_target_ref;
			Raise_named_entity_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_entity_target.production_kind.g_named_entity_target_3, p_named_entity_target_ref);
			return p_named_entity_target_ref;
		}

		//
		// create syntax tree node associated with production
		// named-entity-target: predefined-type

		//

		public named_entity_target named_entity_target_4 (predefined_type p_predefined_type)
		{
			named_entity_target p_named_entity_target_ref = new named_entity_target(p_predefined_type);
			p_predefined_type.parent = p_named_entity_target_ref;
			Raise_named_entity_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_entity_target.production_kind.g_named_entity_target_4, p_named_entity_target_ref);
			return p_named_entity_target_ref;
		}

		//
		// create syntax tree node associated with production
		// named-entity-target: qualified-alias-member

		//

		public named_entity_target named_entity_target_5 (qualified_alias_member p_qualified_alias_member)
		{
			named_entity_target p_named_entity_target_ref = new named_entity_target(p_qualified_alias_member);
			p_qualified_alias_member.parent = p_named_entity_target_ref;
			Raise_named_entity_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_entity_target.production_kind.g_named_entity_target_5, p_named_entity_target_ref);
			return p_named_entity_target_ref;
		}
		#endregion
	};
}
