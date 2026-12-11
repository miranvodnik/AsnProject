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
	// class associated with syntax rule enum-base
	//

	[DataContract]
	public class	enum_base : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule enum-base
		public enum production_kind : ushort	// enumerated production(s) of syntax rule enum-base
		{
			g_enum_base_1 = 1,	// ':' integral-type

			g_enum_base_2 = 2,	// ':' integral-type-name

		};
		#endregion
		#region production markers associated with the syntax rule enum-base

		// markers associated with production: enum-base -> ':' integral-type

		public enum production_marker_1 : ushort
		{
			m_integral_type,
			final
		};

		// markers associated with production: enum-base -> ':' integral-type-name

		public enum production_marker_2 : ushort
		{
			m_integral_type_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule enum-base

		// Constructor declaration(s) associated with production(s) of syntax rule enum-base

		//
		// Constructor associated with the following production(s)
		// enum-base -> ':' integral-type

		//

		public enum_base (SyntaxTreeToken p_token, integral_type p_integral_type) : base ((uint) ProductionID._enum_base_ID, (uint) production_kind.g_enum_base_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_colon = p_token;
			children[1] = m_integral_type = p_integral_type;
		}

		//
		// Constructor associated with the following production(s)
		// enum-base -> ':' integral-type-name

		//

		public enum_base (SyntaxTreeToken p_token, integral_type_name p_integral_type_name) : base ((uint) ProductionID._enum_base_ID, (uint) production_kind.g_enum_base_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_colon = p_token;
			children[1] = m_integral_type_name = p_integral_type_name;
		}

		public enum_base () { }

		// Copy constructor

		public enum_base (enum_base p_enum_base) : base (p_enum_base.id, p_enum_base.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_enum_base.appInfo;
			switch ((production_kind) p_enum_base.kind)
			{
				case production_kind.g_enum_base_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_colon = (p_enum_base.m_colon != null) ? new SyntaxTreeToken (p_enum_base.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_integral_type = (p_enum_base.m_integral_type != null) ? new integral_type (p_enum_base.m_integral_type) : null) != null) m_integral_type.parent = this;
					break;
				case production_kind.g_enum_base_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_colon = (p_enum_base.m_colon != null) ? new SyntaxTreeToken (p_enum_base.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_integral_type_name = (p_enum_base.m_integral_type_name != null) ? new integral_type_name (p_enum_base.m_integral_type_name) : null) != null) m_integral_type_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "enum_base" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new enum_base (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_colon?.Dispose ();
			m_integral_type?.Dispose ();
			m_integral_type_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule enum-base

		// Content changing function(s) associated with production(s) of syntax rule enum-base

		//
		// Content changing function associated with following production(s)
		// enum-base -> ':' integral-type

		//

		public void change(SyntaxTreeToken p_token, integral_type p_integral_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_base_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_colon = p_token;
			children [1] = m_integral_type = p_integral_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// enum-base -> ':' integral-type-name

		//

		public void change(SyntaxTreeToken p_token, integral_type_name p_integral_type_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_base_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_colon = p_token;
			children [1] = m_integral_type_name = p_integral_type_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule enum-base
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_integral_type != null) && m_integral_type.checkInclusion (element) ||
				(m_integral_type_name != null) && m_integral_type_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule enum-base

		//
		// emit production tree node associated with any production of syntax rule enum-base
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_enum_base_1:
					// emit syntax tree node associated with production
					// enum-base: ':' integral-type

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_integral_type.Emit (depth - 1);
				break;
				case production_kind.g_enum_base_2:
					// emit syntax tree node associated with production
					// enum-base: ':' integral-type-name

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_integral_type_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule enum-base
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "enum_base (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_enum_base_1:
					// emit syntax tree node associated with production
					// enum-base: ':' integral-type

					s += "colon";
					s += ' ';
					s += m_integral_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_enum_base_2:
					// emit syntax tree node associated with production
					// enum-base: ':' integral-type-name

					s += "colon";
					s += ' ';
					s += m_integral_type_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule enum-base

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule enum-base with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			enum_base.production_kind kind = (enum_base.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case enum_base.production_kind.g_enum_base_1:
					// traverse syntax tree node associated with production
					// enum-base: ':' integral-type

						m_colon.Visit (visitor, appData);
						m_integral_type.Visit (visitor, appData);
				break;
				case enum_base.production_kind.g_enum_base_2:
					// traverse syntax tree node associated with production
					// enum-base: ':' integral-type-name

						m_colon.Visit (visitor, appData);
						m_integral_type_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_colon?.reparent (this);
			m_integral_type?.reparent (this);
			m_integral_type_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule enum-base
		//

		public void _init ()
		{
			m_colon = null;
			m_integral_type = null;
			m_integral_type_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule enum-base

		// counter of all nodes associated with syntax rule enum-base
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule enum-base
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_integral_type")] public integral_type m_integral_type { get; private set; }
		[DataMember (Name = "m_integral_type_name")] public integral_type_name m_integral_type_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule enum-base

		// delegate function (callback) prototype associated with syntax rule enum-base
		public delegate bool enum_base_Callback (SyntaxTreeCallbackReason reason, enum_base.production_kind kind, enum_base p_enum_base);

		// event associated with syntax rule enum-base
		public event enum_base_Callback enum_base_Event;

		// event trigger associated with syntax rule enum-base
		public bool Raise_enum_base_Event (SyntaxTreeCallbackReason reason, enum_base.production_kind kind, enum_base p_enum_base)
		{
			bool? status = enum_base_Event?.Invoke (reason, kind, p_enum_base);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule enum-base
		//
		// traverse syntax tree node associated with any production of syntax rule enum-base
		//

		public void Traverse (enum_base p_enum_base)
		{
			if (p_enum_base.isLocked())
				return;
			p_enum_base.dolock();
			enum_base.production_kind kind = (enum_base.production_kind) p_enum_base.kind;
			p_enum_base.turn_reset ();
			if (Raise_enum_base_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_enum_base))
			switch (kind)
			{
				case enum_base.production_kind.g_enum_base_1:
					// traverse syntax tree node associated with production
					// enum-base: ':' integral-type

					if (Raise_enum_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_base))
						Traverse (p_enum_base.m_integral_type);
					p_enum_base.turn_inc ();
					Raise_enum_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_base);
				break;
				case enum_base.production_kind.g_enum_base_2:
					// traverse syntax tree node associated with production
					// enum-base: ':' integral-type-name

					if (Raise_enum_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_base))
						Traverse (p_enum_base.m_integral_type_name);
					p_enum_base.turn_inc ();
					Raise_enum_base_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_base);
				break;
			}
			Raise_enum_base_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_enum_base);
			p_enum_base.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule enum-base
		//

		public void TraverseCommon (enum_base p_enum_base)
		{
			enum_base.production_kind kind = (enum_base.production_kind) p_enum_base.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_enum_base))
			switch (kind)
			{
				case enum_base.production_kind.g_enum_base_1:
					// traverse syntax tree node associated with production
					// enum-base: ':' integral-type

						TraverseCommon (p_enum_base.m_colon);
						TraverseCommon (p_enum_base.m_integral_type);
				break;
				case enum_base.production_kind.g_enum_base_2:
					// traverse syntax tree node associated with production
					// enum-base: ':' integral-type-name

						TraverseCommon (p_enum_base.m_colon);
						TraverseCommon (p_enum_base.m_integral_type_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_enum_base);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule enum-base

		//
		// create syntax tree node associated with production
		// enum-base: ':' integral-type

		//

		public enum_base enum_base_1 (SyntaxTreeToken p_token, integral_type p_integral_type)
		{
			enum_base p_enum_base_ref = new enum_base(p_token, p_integral_type);
			p_token.parent = p_enum_base_ref;
			p_integral_type.parent = p_enum_base_ref;
			Raise_enum_base_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_base.production_kind.g_enum_base_1, p_enum_base_ref);
			return p_enum_base_ref;
		}

		//
		// create syntax tree node associated with production
		// enum-base: ':' integral-type-name

		//

		public enum_base enum_base_2 (SyntaxTreeToken p_token, integral_type_name p_integral_type_name)
		{
			enum_base p_enum_base_ref = new enum_base(p_token, p_integral_type_name);
			p_token.parent = p_enum_base_ref;
			p_integral_type_name.parent = p_enum_base_ref;
			Raise_enum_base_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_base.production_kind.g_enum_base_2, p_enum_base_ref);
			return p_enum_base_ref;
		}
		#endregion
	};
}
