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
	// class associated with syntax rule class-type
	//

	[DataContract]
	public class	class_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule class-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule class-type
		{
			g_class_type_1 = 1,	// type-name

			g_class_type_2 = 2,	// object

			g_class_type_3 = 3,	// string

		};
		#endregion
		#region production markers associated with the syntax rule class-type

		// markers associated with production: class-type -> type-name

		public enum production_marker_1 : ushort
		{
			m_type_name,
			final
		};

		// markers associated with production: class-type -> object

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: class-type -> string

		public enum production_marker_3 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule class-type

		// Constructor declaration(s) associated with production(s) of syntax rule class-type

		//
		// Constructor associated with the following production(s)
		// class-type -> type-name

		//

		public class_type (type_name p_type_name) : base ((uint) ProductionID._class_type_ID, (uint) production_kind.g_class_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_name = p_type_name;
		}

		//
		// Constructor associated with the following production(s)
		// class-type -> object

		// class-type -> string

		//

		public class_type (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._class_type_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_class_type_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_object = p_token;
				break;
			case production_kind.g_class_type_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_string = p_token;
				break;
			default:
				{
					string[] args = new string[] { "class_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public class_type () { }

		// Copy constructor

		public class_type (class_type p_class_type) : base (p_class_type.id, p_class_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_class_type.appInfo;
			switch ((production_kind) p_class_type.kind)
			{
				case production_kind.g_class_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_name = (p_class_type.m_type_name != null) ? new type_name (p_class_type.m_type_name) : null) != null) m_type_name.parent = this;
					break;
				case production_kind.g_class_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_object = (p_class_type.m_object != null) ? new SyntaxTreeToken (p_class_type.m_object) : null) != null) m_object.parent = this;
					break;
				case production_kind.g_class_type_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_string = (p_class_type.m_string != null) ? new SyntaxTreeToken (p_class_type.m_string) : null) != null) m_string.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "class_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new class_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type_name?.Dispose ();
			m_object?.Dispose ();
			m_string?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule class-type

		// Content changing function(s) associated with production(s) of syntax rule class-type

		//
		// Content changing function associated with following production(s)
		// class-type -> type-name

		//

		public void change(type_name p_type_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_class_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_name = p_type_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// class-type -> object

		// class-type -> string

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_class_type_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_object = p_token;
				break;
			case production_kind.g_class_type_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_string = p_token;
				break;
			default:
				{
					string[] args = new string[] { "class_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule class-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type_name != null) && m_type_name.checkInclusion (element) ||
				(m_object != null) && m_object.checkInclusion (element) ||
				(m_string != null) && m_string.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule class-type

		//
		// emit production tree node associated with any production of syntax rule class-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_class_type_1:
					// emit syntax tree node associated with production
					// class-type: type-name

					s += m_type_name.Emit (depth - 1);
				break;
				case production_kind.g_class_type_2:
					// emit syntax tree node associated with production
					// class-type: object

					s += m_object.Emit (depth - 1);
				break;
				case production_kind.g_class_type_3:
					// emit syntax tree node associated with production
					// class-type: string

					s += m_string.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule class-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "class_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_class_type_1:
					// emit syntax tree node associated with production
					// class-type: type-name

					s += m_type_name.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_class_type_2:
					// emit syntax tree node associated with production
					// class-type: object

					s += "object";
				break;
				case production_kind.g_class_type_3:
					// emit syntax tree node associated with production
					// class-type: string

					s += "string";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule class-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule class-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			class_type.production_kind kind = (class_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case class_type.production_kind.g_class_type_1:
					// traverse syntax tree node associated with production
					// class-type: type-name

						m_type_name.Visit (visitor, appData);
				break;
				case class_type.production_kind.g_class_type_2:
					// traverse syntax tree node associated with production
					// class-type: object

						m_object.Visit (visitor, appData);
				break;
				case class_type.production_kind.g_class_type_3:
					// traverse syntax tree node associated with production
					// class-type: string

						m_string.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type_name?.reparent (this);
			m_object?.reparent (this);
			m_string?.reparent (this);
		}

		//
		// initialize object associated with syntax rule class-type
		//

		public void _init ()
		{
			m_type_name = null;
			m_object = null;
			m_string = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule class-type

		// counter of all nodes associated with syntax rule class-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule class-type
		[DataMember (Name = "m_type_name")] public type_name m_type_name { get; private set; }
		[DataMember (Name = "m_object")] public SyntaxTreeToken m_object { get; private set; }
		[DataMember (Name = "m_string")] public SyntaxTreeToken m_string { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule class-type

		// delegate function (callback) prototype associated with syntax rule class-type
		public delegate bool class_type_Callback (SyntaxTreeCallbackReason reason, class_type.production_kind kind, class_type p_class_type);

		// event associated with syntax rule class-type
		public event class_type_Callback class_type_Event;

		// event trigger associated with syntax rule class-type
		public bool Raise_class_type_Event (SyntaxTreeCallbackReason reason, class_type.production_kind kind, class_type p_class_type)
		{
			bool? status = class_type_Event?.Invoke (reason, kind, p_class_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule class-type
		//
		// traverse syntax tree node associated with any production of syntax rule class-type
		//

		public void Traverse (class_type p_class_type)
		{
			if (p_class_type.isLocked())
				return;
			p_class_type.dolock();
			class_type.production_kind kind = (class_type.production_kind) p_class_type.kind;
			p_class_type.turn_reset ();
			if (Raise_class_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_class_type))
			switch (kind)
			{
				case class_type.production_kind.g_class_type_1:
					// traverse syntax tree node associated with production
					// class-type: type-name

					if (Raise_class_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_type))
						Traverse (p_class_type.m_type_name);
					p_class_type.turn_inc ();
					Raise_class_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_type);
				break;
				case class_type.production_kind.g_class_type_2:
					// traverse syntax tree node associated with production
					// class-type: object

				break;
				case class_type.production_kind.g_class_type_3:
					// traverse syntax tree node associated with production
					// class-type: string

				break;
			}
			Raise_class_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_class_type);
			p_class_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule class-type
		//

		public void TraverseCommon (class_type p_class_type)
		{
			class_type.production_kind kind = (class_type.production_kind) p_class_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_class_type))
			switch (kind)
			{
				case class_type.production_kind.g_class_type_1:
					// traverse syntax tree node associated with production
					// class-type: type-name

						TraverseCommon (p_class_type.m_type_name);
				break;
				case class_type.production_kind.g_class_type_2:
					// traverse syntax tree node associated with production
					// class-type: object

						TraverseCommon (p_class_type.m_object);
				break;
				case class_type.production_kind.g_class_type_3:
					// traverse syntax tree node associated with production
					// class-type: string

						TraverseCommon (p_class_type.m_string);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_class_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule class-type

		//
		// create syntax tree node associated with production
		// class-type: type-name

		//

		public class_type class_type_1 (type_name p_type_name)
		{
			class_type p_class_type_ref = new class_type(p_type_name);
			p_type_name.parent = p_class_type_ref;
			Raise_class_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_type.production_kind.g_class_type_1, p_class_type_ref);
			return p_class_type_ref;
		}

		//
		// create syntax tree node associated with production
		// class-type: object

		//

		public class_type class_type_2 (SyntaxTreeToken p_token)
		{
			class_type p_class_type_ref = new class_type(p_token, 2);
			p_token.parent = p_class_type_ref;
			Raise_class_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_type.production_kind.g_class_type_2, p_class_type_ref);
			return p_class_type_ref;
		}

		//
		// create syntax tree node associated with production
		// class-type: string

		//

		public class_type class_type_3 (SyntaxTreeToken p_token)
		{
			class_type p_class_type_ref = new class_type(p_token, 3);
			p_token.parent = p_class_type_ref;
			Raise_class_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_type.production_kind.g_class_type_3, p_class_type_ref);
			return p_class_type_ref;
		}
		#endregion
	};
}
