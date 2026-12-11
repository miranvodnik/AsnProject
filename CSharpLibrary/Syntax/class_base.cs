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
	// class associated with syntax rule class-base
	//

	[DataContract]
	public class	class_base : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule class-base
		public enum production_kind : ushort	// enumerated production(s) of syntax rule class-base
		{
			g_class_base_1 = 1,	// ':' class-type

			g_class_base_2 = 2,	// ':' interface-type-list

			g_class_base_3 = 3,	// ':' class-type ',' interface-type-list

		};
		#endregion
		#region production markers associated with the syntax rule class-base

		// markers associated with production: class-base -> ':' class-type

		public enum production_marker_1 : ushort
		{
			m_class_type,
			final
		};

		// markers associated with production: class-base -> ':' interface-type-list

		public enum production_marker_2 : ushort
		{
			m_interface_type_list,
			final
		};

		// markers associated with production: class-base -> ':' class-type ',' interface-type-list

		public enum production_marker_3 : ushort
		{
			m_class_type,
			m_interface_type_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule class-base

		// Constructor declaration(s) associated with production(s) of syntax rule class-base

		//
		// Constructor associated with the following production(s)
		// class-base -> ':' class-type

		//

		public class_base (SyntaxTreeToken p_token, class_type p_class_type) : base ((uint) ProductionID._class_base_ID, (uint) production_kind.g_class_base_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_colon = p_token;
			children[1] = m_class_type = p_class_type;
		}

		//
		// Constructor associated with the following production(s)
		// class-base -> ':' interface-type-list

		//

		public class_base (SyntaxTreeToken p_token, interface_type_list p_interface_type_list) : base ((uint) ProductionID._class_base_ID, (uint) production_kind.g_class_base_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_colon = p_token;
			children[1] = m_interface_type_list = p_interface_type_list;
		}

		//
		// Constructor associated with the following production(s)
		// class-base -> ':' class-type ',' interface-type-list

		//

		public class_base (SyntaxTreeToken p_token, class_type p_class_type, SyntaxTreeToken p_token_1, interface_type_list p_interface_type_list) : base ((uint) ProductionID._class_base_ID, (uint) production_kind.g_class_base_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_colon = p_token;
			children[1] = m_class_type = p_class_type;
			children[2] = m_comma = p_token_1;
			children[3] = m_interface_type_list = p_interface_type_list;
		}

		public class_base () { }

		// Copy constructor

		public class_base (class_base p_class_base) : base (p_class_base.id, p_class_base.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_class_base.appInfo;
			switch ((production_kind) p_class_base.kind)
			{
				case production_kind.g_class_base_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_colon = (p_class_base.m_colon != null) ? new SyntaxTreeToken (p_class_base.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_class_type = (p_class_base.m_class_type != null) ? new class_type (p_class_base.m_class_type) : null) != null) m_class_type.parent = this;
					break;
				case production_kind.g_class_base_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_colon = (p_class_base.m_colon != null) ? new SyntaxTreeToken (p_class_base.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_interface_type_list = (p_class_base.m_interface_type_list != null) ? new interface_type_list (p_class_base.m_interface_type_list) : null) != null) m_interface_type_list.parent = this;
					break;
				case production_kind.g_class_base_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_colon = (p_class_base.m_colon != null) ? new SyntaxTreeToken (p_class_base.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_class_type = (p_class_base.m_class_type != null) ? new class_type (p_class_base.m_class_type) : null) != null) m_class_type.parent = this;
					if ((children [2] = m_comma = (p_class_base.m_comma != null) ? new SyntaxTreeToken (p_class_base.m_comma) : null) != null) m_comma.parent = this;
					if ((children [3] = m_interface_type_list = (p_class_base.m_interface_type_list != null) ? new interface_type_list (p_class_base.m_interface_type_list) : null) != null) m_interface_type_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "class_base" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new class_base (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_colon?.Dispose ();
			m_class_type?.Dispose ();
			m_interface_type_list?.Dispose ();
			m_comma?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule class-base

		// Content changing function(s) associated with production(s) of syntax rule class-base

		//
		// Content changing function associated with following production(s)
		// class-base -> ':' class-type

		//

		public void change(SyntaxTreeToken p_token, class_type p_class_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_class_base_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_colon = p_token;
			children [1] = m_class_type = p_class_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// class-base -> ':' interface-type-list

		//

		public void change(SyntaxTreeToken p_token, interface_type_list p_interface_type_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_class_base_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_colon = p_token;
			children [1] = m_interface_type_list = p_interface_type_list;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// class-base -> ':' class-type ',' interface-type-list

		//

		public void change(SyntaxTreeToken p_token, class_type p_class_type, SyntaxTreeToken p_token_1, interface_type_list p_interface_type_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_class_base_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_colon = p_token;
			children [1] = m_class_type = p_class_type;
			children [2] = m_comma = p_token_1;
			children [3] = m_interface_type_list = p_interface_type_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule class-base
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_class_type != null) && m_class_type.checkInclusion (element) ||
				(m_interface_type_list != null) && m_interface_type_list.checkInclusion (element) ||
				(m_comma != null) && m_comma.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule class-base

		//
		// emit production tree node associated with any production of syntax rule class-base
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_class_base_1:
					// emit syntax tree node associated with production
					// class-base: ':' class-type

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_class_type.Emit (depth - 1);
				break;
				case production_kind.g_class_base_2:
					// emit syntax tree node associated with production
					// class-base: ':' interface-type-list

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_interface_type_list.Emit (depth - 1);
				break;
				case production_kind.g_class_base_3:
					// emit syntax tree node associated with production
					// class-base: ':' class-type ',' interface-type-list

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_class_type.Emit (depth - 1);
					s += " ";
					s += m_comma.Emit (depth - 1);
					s += " ";
					s += m_interface_type_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule class-base
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "class_base (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_class_base_1:
					// emit syntax tree node associated with production
					// class-base: ':' class-type

					s += "colon";
					s += ' ';
					s += m_class_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_class_base_2:
					// emit syntax tree node associated with production
					// class-base: ':' interface-type-list

					s += "colon";
					s += ' ';
					s += m_interface_type_list.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_class_base_3:
					// emit syntax tree node associated with production
					// class-base: ':' class-type ',' interface-type-list

					s += "colon";
					s += ' ';
					s += m_class_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "comma";
					s += ' ';
					s += m_interface_type_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule class-base

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule class-base with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			class_base.production_kind kind = (class_base.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case class_base.production_kind.g_class_base_1:
					// traverse syntax tree node associated with production
					// class-base: ':' class-type

						m_colon.Visit (visitor, appData);
						m_class_type.Visit (visitor, appData);
				break;
				case class_base.production_kind.g_class_base_2:
					// traverse syntax tree node associated with production
					// class-base: ':' interface-type-list

						m_colon.Visit (visitor, appData);
						m_interface_type_list.Visit (visitor, appData);
				break;
				case class_base.production_kind.g_class_base_3:
					// traverse syntax tree node associated with production
					// class-base: ':' class-type ',' interface-type-list

						m_colon.Visit (visitor, appData);
						m_class_type.Visit (visitor, appData);
						m_comma.Visit (visitor, appData);
						m_interface_type_list.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_colon?.reparent (this);
			m_class_type?.reparent (this);
			m_interface_type_list?.reparent (this);
			m_comma?.reparent (this);
		}

		//
		// initialize object associated with syntax rule class-base
		//

		public void _init ()
		{
			m_colon = null;
			m_class_type = null;
			m_interface_type_list = null;
			m_comma = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule class-base

		// counter of all nodes associated with syntax rule class-base
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule class-base
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_class_type")] public class_type m_class_type { get; private set; }
		[DataMember (Name = "m_interface_type_list")] public interface_type_list m_interface_type_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule class-base

		// delegate function (callback) prototype associated with syntax rule class-base
		public delegate bool class_base_Callback (SyntaxTreeCallbackReason reason, class_base.production_kind kind, class_base p_class_base);

		// event associated with syntax rule class-base
		public event class_base_Callback class_base_Event;

		// event trigger associated with syntax rule class-base
		public bool Raise_class_base_Event (SyntaxTreeCallbackReason reason, class_base.production_kind kind, class_base p_class_base)
		{
			bool? status = class_base_Event?.Invoke (reason, kind, p_class_base);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule class-base
		//
		// traverse syntax tree node associated with any production of syntax rule class-base
		//

		public void Traverse (class_base p_class_base)
		{
			if (p_class_base.isLocked())
				return;
			p_class_base.dolock();
			class_base.production_kind kind = (class_base.production_kind) p_class_base.kind;
			p_class_base.turn_reset ();
			if (Raise_class_base_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_class_base))
			switch (kind)
			{
				case class_base.production_kind.g_class_base_1:
					// traverse syntax tree node associated with production
					// class-base: ':' class-type

					if (Raise_class_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_base))
						Traverse (p_class_base.m_class_type);
					p_class_base.turn_inc ();
					Raise_class_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_base);
				break;
				case class_base.production_kind.g_class_base_2:
					// traverse syntax tree node associated with production
					// class-base: ':' interface-type-list

					if (Raise_class_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_base))
						Traverse (p_class_base.m_interface_type_list);
					p_class_base.turn_inc ();
					Raise_class_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_base);
				break;
				case class_base.production_kind.g_class_base_3:
					// traverse syntax tree node associated with production
					// class-base: ':' class-type ',' interface-type-list

					if (Raise_class_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_base))
						Traverse (p_class_base.m_class_type);
					p_class_base.turn_inc ();
					if (Raise_class_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_base))
						Traverse (p_class_base.m_interface_type_list);
					p_class_base.turn_inc ();
					Raise_class_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_base);
				break;
			}
			Raise_class_base_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_class_base);
			p_class_base.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule class-base
		//

		public void TraverseCommon (class_base p_class_base)
		{
			class_base.production_kind kind = (class_base.production_kind) p_class_base.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_class_base))
			switch (kind)
			{
				case class_base.production_kind.g_class_base_1:
					// traverse syntax tree node associated with production
					// class-base: ':' class-type

						TraverseCommon (p_class_base.m_colon);
						TraverseCommon (p_class_base.m_class_type);
				break;
				case class_base.production_kind.g_class_base_2:
					// traverse syntax tree node associated with production
					// class-base: ':' interface-type-list

						TraverseCommon (p_class_base.m_colon);
						TraverseCommon (p_class_base.m_interface_type_list);
				break;
				case class_base.production_kind.g_class_base_3:
					// traverse syntax tree node associated with production
					// class-base: ':' class-type ',' interface-type-list

						TraverseCommon (p_class_base.m_colon);
						TraverseCommon (p_class_base.m_class_type);
						TraverseCommon (p_class_base.m_comma);
						TraverseCommon (p_class_base.m_interface_type_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_class_base);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule class-base

		//
		// create syntax tree node associated with production
		// class-base: ':' class-type

		//

		public class_base class_base_1 (SyntaxTreeToken p_token, class_type p_class_type)
		{
			class_base p_class_base_ref = new class_base(p_token, p_class_type);
			p_token.parent = p_class_base_ref;
			p_class_type.parent = p_class_base_ref;
			Raise_class_base_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_base.production_kind.g_class_base_1, p_class_base_ref);
			return p_class_base_ref;
		}

		//
		// create syntax tree node associated with production
		// class-base: ':' interface-type-list

		//

		public class_base class_base_2 (SyntaxTreeToken p_token, interface_type_list p_interface_type_list)
		{
			class_base p_class_base_ref = new class_base(p_token, p_interface_type_list);
			p_token.parent = p_class_base_ref;
			p_interface_type_list.parent = p_class_base_ref;
			Raise_class_base_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_base.production_kind.g_class_base_2, p_class_base_ref);
			return p_class_base_ref;
		}

		//
		// create syntax tree node associated with production
		// class-base: ':' class-type ',' interface-type-list

		//

		public class_base class_base_3 (SyntaxTreeToken p_token, class_type p_class_type, SyntaxTreeToken p_token_1, interface_type_list p_interface_type_list)
		{
			class_base p_class_base_ref = new class_base(p_token, p_class_type, p_token_1, p_interface_type_list);
			p_token.parent = p_class_base_ref;
			p_class_type.parent = p_class_base_ref;
			p_token_1.parent = p_class_base_ref;
			p_interface_type_list.parent = p_class_base_ref;
			Raise_class_base_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_base.production_kind.g_class_base_3, p_class_base_ref);
			return p_class_base_ref;
		}
		#endregion
	};
}
