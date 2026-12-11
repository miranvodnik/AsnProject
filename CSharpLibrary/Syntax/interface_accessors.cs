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
	// class associated with syntax rule interface-accessors
	//

	[DataContract]
	public class	interface_accessors : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-accessors
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-accessors
		{
			g_interface_accessors_1 = 1,	// attributes-optional get ';'

			g_interface_accessors_2 = 2,	// attributes-optional set ';'

			g_interface_accessors_3 = 3,	// attributes-optional get ';' attributes-optional set ';'

			g_interface_accessors_4 = 4,	// attributes-optional set ';' attributes-optional get ';'

		};
		#endregion
		#region production markers associated with the syntax rule interface-accessors

		// markers associated with production: interface-accessors -> attributes-optional get ';'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			final
		};

		// markers associated with production: interface-accessors -> attributes-optional set ';'

		public enum production_marker_2 : ushort
		{
			m_attributes_optional,
			final
		};

		// markers associated with production: interface-accessors -> attributes-optional get ';' attributes-optional set ';'

		public enum production_marker_3 : ushort
		{
			m_attributes_optional,
			m_attributes_optional_1,
			final
		};

		// markers associated with production: interface-accessors -> attributes-optional set ';' attributes-optional get ';'

		public enum production_marker_4 : ushort
		{
			m_attributes_optional,
			m_attributes_optional_1,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-accessors

		// Constructor declaration(s) associated with production(s) of syntax rule interface-accessors

		//
		// Constructor associated with the following production(s)
		// interface-accessors -> attributes-optional get ';'

		// interface-accessors -> attributes-optional set ';'

		//

		public interface_accessors (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, int kind) : base ((uint) ProductionID._interface_accessors_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_interface_accessors_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_attributes_optional = p_attributes_optional;
				children[1] = m_get = p_token;
				children[2] = m_semicolon = p_token_1;
				break;
			case production_kind.g_interface_accessors_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children[0] = m_attributes_optional = p_attributes_optional;
				children[1] = m_set = p_token;
				children[2] = m_semicolon = p_token_1;
				break;
			default:
				{
					string[] args = new string[] { "interface_accessors" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// interface-accessors -> attributes-optional get ';' attributes-optional set ';'

		// interface-accessors -> attributes-optional set ';' attributes-optional get ';'

		//

		public interface_accessors (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, attributes_optional p_attributes_optional_1, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, int kind) : base ((uint) ProductionID._interface_accessors_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_interface_accessors_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
				children[0] = m_attributes_optional = p_attributes_optional;
				children[1] = m_get = p_token;
				children[2] = m_semicolon = p_token_1;
				children[3] = m_attributes_optional_1 = p_attributes_optional_1;
				children[4] = m_set = p_token_2;
				children[5] = m_semicolon_1 = p_token_3;
				break;
			case production_kind.g_interface_accessors_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
				children[0] = m_attributes_optional = p_attributes_optional;
				children[1] = m_set = p_token;
				children[2] = m_semicolon = p_token_1;
				children[3] = m_attributes_optional_1 = p_attributes_optional_1;
				children[4] = m_get = p_token_2;
				children[5] = m_semicolon_1 = p_token_3;
				break;
			default:
				{
					string[] args = new string[] { "interface_accessors" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public interface_accessors () { }

		// Copy constructor

		public interface_accessors (interface_accessors p_interface_accessors) : base (p_interface_accessors.id, p_interface_accessors.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_accessors.appInfo;
			switch ((production_kind) p_interface_accessors.kind)
			{
				case production_kind.g_interface_accessors_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_attributes_optional = (p_interface_accessors.m_attributes_optional != null) ? new attributes_optional (p_interface_accessors.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_get = (p_interface_accessors.m_get != null) ? new SyntaxTreeToken (p_interface_accessors.m_get) : null) != null) m_get.parent = this;
					if ((children [2] = m_semicolon = (p_interface_accessors.m_semicolon != null) ? new SyntaxTreeToken (p_interface_accessors.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_interface_accessors_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_attributes_optional = (p_interface_accessors.m_attributes_optional != null) ? new attributes_optional (p_interface_accessors.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_set = (p_interface_accessors.m_set != null) ? new SyntaxTreeToken (p_interface_accessors.m_set) : null) != null) m_set.parent = this;
					if ((children [2] = m_semicolon = (p_interface_accessors.m_semicolon != null) ? new SyntaxTreeToken (p_interface_accessors.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_interface_accessors_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_attributes_optional = (p_interface_accessors.m_attributes_optional != null) ? new attributes_optional (p_interface_accessors.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_get = (p_interface_accessors.m_get != null) ? new SyntaxTreeToken (p_interface_accessors.m_get) : null) != null) m_get.parent = this;
					if ((children [2] = m_semicolon = (p_interface_accessors.m_semicolon != null) ? new SyntaxTreeToken (p_interface_accessors.m_semicolon) : null) != null) m_semicolon.parent = this;
					if ((children [3] = m_attributes_optional_1 = (p_interface_accessors.m_attributes_optional_1 != null) ? new attributes_optional (p_interface_accessors.m_attributes_optional_1) : null) != null) m_attributes_optional_1.parent = this;
					if ((children [4] = m_set = (p_interface_accessors.m_set != null) ? new SyntaxTreeToken (p_interface_accessors.m_set) : null) != null) m_set.parent = this;
					if ((children [5] = m_semicolon_1 = (p_interface_accessors.m_semicolon_1 != null) ? new SyntaxTreeToken (p_interface_accessors.m_semicolon_1) : null) != null) m_semicolon_1.parent = this;
					break;
				case production_kind.g_interface_accessors_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_attributes_optional = (p_interface_accessors.m_attributes_optional != null) ? new attributes_optional (p_interface_accessors.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_set = (p_interface_accessors.m_set != null) ? new SyntaxTreeToken (p_interface_accessors.m_set) : null) != null) m_set.parent = this;
					if ((children [2] = m_semicolon = (p_interface_accessors.m_semicolon != null) ? new SyntaxTreeToken (p_interface_accessors.m_semicolon) : null) != null) m_semicolon.parent = this;
					if ((children [3] = m_attributes_optional_1 = (p_interface_accessors.m_attributes_optional_1 != null) ? new attributes_optional (p_interface_accessors.m_attributes_optional_1) : null) != null) m_attributes_optional_1.parent = this;
					if ((children [4] = m_get = (p_interface_accessors.m_get != null) ? new SyntaxTreeToken (p_interface_accessors.m_get) : null) != null) m_get.parent = this;
					if ((children [5] = m_semicolon_1 = (p_interface_accessors.m_semicolon_1 != null) ? new SyntaxTreeToken (p_interface_accessors.m_semicolon_1) : null) != null) m_semicolon_1.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_accessors" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_accessors (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_attributes_optional_1?.Dispose ();
			m_get?.Dispose ();
			m_semicolon?.Dispose ();
			m_semicolon_1?.Dispose ();
			m_set?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-accessors

		// Content changing function(s) associated with production(s) of syntax rule interface-accessors

		//
		// Content changing function associated with following production(s)
		// interface-accessors -> attributes-optional get ';'

		// interface-accessors -> attributes-optional set ';'

		//

		public void change(attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_interface_accessors_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_attributes_optional = p_attributes_optional;
				children [1] = m_get = p_token;
				children [2] = m_semicolon = p_token_1;
				break;
			case production_kind.g_interface_accessors_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
				children [0] = m_attributes_optional = p_attributes_optional;
				children [1] = m_set = p_token;
				children [2] = m_semicolon = p_token_1;
				break;
			default:
				{
					string[] args = new string[] { "interface_accessors" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interface-accessors -> attributes-optional get ';' attributes-optional set ';'

		// interface-accessors -> attributes-optional set ';' attributes-optional get ';'

		//

		public void change(attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, attributes_optional p_attributes_optional_1, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_interface_accessors_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
				children [0] = m_attributes_optional = p_attributes_optional;
				children [1] = m_get = p_token;
				children [2] = m_semicolon = p_token_1;
				children [3] = m_attributes_optional_1 = p_attributes_optional_1;
				children [4] = m_set = p_token_2;
				children [5] = m_semicolon_1 = p_token_3;
				break;
			case production_kind.g_interface_accessors_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
				children [0] = m_attributes_optional = p_attributes_optional;
				children [1] = m_set = p_token;
				children [2] = m_semicolon = p_token_1;
				children [3] = m_attributes_optional_1 = p_attributes_optional_1;
				children [4] = m_get = p_token_2;
				children [5] = m_semicolon_1 = p_token_3;
				break;
			default:
				{
					string[] args = new string[] { "interface_accessors" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-accessors
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_attributes_optional_1 != null) && m_attributes_optional_1.checkInclusion (element) ||
				(m_get != null) && m_get.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				(m_semicolon_1 != null) && m_semicolon_1.checkInclusion (element) ||
				(m_set != null) && m_set.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-accessors

		//
		// emit production tree node associated with any production of syntax rule interface-accessors
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_accessors_1:
					// emit syntax tree node associated with production
					// interface-accessors: attributes-optional get ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_get.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_interface_accessors_2:
					// emit syntax tree node associated with production
					// interface-accessors: attributes-optional set ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_set.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_interface_accessors_3:
					// emit syntax tree node associated with production
					// interface-accessors: attributes-optional get ';' attributes-optional set ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_get.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
					s += " ";
					s += m_attributes_optional_1.Emit (depth - 1);
					s += " ";
					s += m_set.Emit (depth - 1);
					s += " ";
					s += m_semicolon_1.Emit (depth - 1);
				break;
				case production_kind.g_interface_accessors_4:
					// emit syntax tree node associated with production
					// interface-accessors: attributes-optional set ';' attributes-optional get ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_set.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
					s += " ";
					s += m_attributes_optional_1.Emit (depth - 1);
					s += " ";
					s += m_get.Emit (depth - 1);
					s += " ";
					s += m_semicolon_1.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-accessors
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_accessors (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_accessors_1:
					// emit syntax tree node associated with production
					// interface-accessors: attributes-optional get ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "get";
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_interface_accessors_2:
					// emit syntax tree node associated with production
					// interface-accessors: attributes-optional set ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "set";
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_interface_accessors_3:
					// emit syntax tree node associated with production
					// interface-accessors: attributes-optional get ';' attributes-optional set ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "get";
					s += ' ';
					s += "semicolon";
					s += ' ';
					s += m_attributes_optional_1.EmitProductionTree (depth - 1);
					s += ' ';
					s += "set";
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_interface_accessors_4:
					// emit syntax tree node associated with production
					// interface-accessors: attributes-optional set ';' attributes-optional get ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "set";
					s += ' ';
					s += "semicolon";
					s += ' ';
					s += m_attributes_optional_1.EmitProductionTree (depth - 1);
					s += ' ';
					s += "get";
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-accessors

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-accessors with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_accessors.production_kind kind = (interface_accessors.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_accessors.production_kind.g_interface_accessors_1:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional get ';'

						m_attributes_optional.Visit (visitor, appData);
						m_get.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case interface_accessors.production_kind.g_interface_accessors_2:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional set ';'

						m_attributes_optional.Visit (visitor, appData);
						m_set.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case interface_accessors.production_kind.g_interface_accessors_3:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional get ';' attributes-optional set ';'

						m_attributes_optional.Visit (visitor, appData);
						m_get.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
						m_attributes_optional_1.Visit (visitor, appData);
						m_set.Visit (visitor, appData);
						m_semicolon_1.Visit (visitor, appData);
				break;
				case interface_accessors.production_kind.g_interface_accessors_4:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional set ';' attributes-optional get ';'

						m_attributes_optional.Visit (visitor, appData);
						m_set.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
						m_attributes_optional_1.Visit (visitor, appData);
						m_get.Visit (visitor, appData);
						m_semicolon_1.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_attributes_optional_1?.reparent (this);

			m_get?.reparent (this);
			m_semicolon?.reparent (this);
			m_semicolon_1?.reparent (this);

			m_set?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-accessors
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_attributes_optional_1 = null;
			m_get = null;
			m_semicolon = null;
			m_semicolon_1 = null;
			m_set = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-accessors

		// counter of all nodes associated with syntax rule interface-accessors
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-accessors
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_attributes_optional_1")] public attributes_optional m_attributes_optional_1 { get; private set; }
		[DataMember (Name = "m_get")] public SyntaxTreeToken m_get { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		[DataMember (Name = "m_semicolon_1")] public SyntaxTreeToken m_semicolon_1 { get; private set; }
		[DataMember (Name = "m_set")] public SyntaxTreeToken m_set { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-accessors

		// delegate function (callback) prototype associated with syntax rule interface-accessors
		public delegate bool interface_accessors_Callback (SyntaxTreeCallbackReason reason, interface_accessors.production_kind kind, interface_accessors p_interface_accessors);

		// event associated with syntax rule interface-accessors
		public event interface_accessors_Callback interface_accessors_Event;

		// event trigger associated with syntax rule interface-accessors
		public bool Raise_interface_accessors_Event (SyntaxTreeCallbackReason reason, interface_accessors.production_kind kind, interface_accessors p_interface_accessors)
		{
			bool? status = interface_accessors_Event?.Invoke (reason, kind, p_interface_accessors);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-accessors
		//
		// traverse syntax tree node associated with any production of syntax rule interface-accessors
		//

		public void Traverse (interface_accessors p_interface_accessors)
		{
			if (p_interface_accessors.isLocked())
				return;
			p_interface_accessors.dolock();
			interface_accessors.production_kind kind = (interface_accessors.production_kind) p_interface_accessors.kind;
			p_interface_accessors.turn_reset ();
			if (Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_accessors))
			switch (kind)
			{
				case interface_accessors.production_kind.g_interface_accessors_1:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional get ';'

					if (Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors))
						Traverse (p_interface_accessors.m_attributes_optional);
					p_interface_accessors.turn_inc ();
					Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors);
				break;
				case interface_accessors.production_kind.g_interface_accessors_2:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional set ';'

					if (Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors))
						Traverse (p_interface_accessors.m_attributes_optional);
					p_interface_accessors.turn_inc ();
					Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors);
				break;
				case interface_accessors.production_kind.g_interface_accessors_3:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional get ';' attributes-optional set ';'

					if (Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors))
						Traverse (p_interface_accessors.m_attributes_optional);
					p_interface_accessors.turn_inc ();
					if (Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors))
						Traverse (p_interface_accessors.m_attributes_optional_1);
					p_interface_accessors.turn_inc ();
					Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors);
				break;
				case interface_accessors.production_kind.g_interface_accessors_4:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional set ';' attributes-optional get ';'

					if (Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors))
						Traverse (p_interface_accessors.m_attributes_optional);
					p_interface_accessors.turn_inc ();
					if (Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors))
						Traverse (p_interface_accessors.m_attributes_optional_1);
					p_interface_accessors.turn_inc ();
					Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_accessors);
				break;
			}
			Raise_interface_accessors_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_accessors);
			p_interface_accessors.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-accessors
		//

		public void TraverseCommon (interface_accessors p_interface_accessors)
		{
			interface_accessors.production_kind kind = (interface_accessors.production_kind) p_interface_accessors.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_accessors))
			switch (kind)
			{
				case interface_accessors.production_kind.g_interface_accessors_1:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional get ';'

						TraverseCommon (p_interface_accessors.m_attributes_optional);
						TraverseCommon (p_interface_accessors.m_get);
						TraverseCommon (p_interface_accessors.m_semicolon);
				break;
				case interface_accessors.production_kind.g_interface_accessors_2:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional set ';'

						TraverseCommon (p_interface_accessors.m_attributes_optional);
						TraverseCommon (p_interface_accessors.m_set);
						TraverseCommon (p_interface_accessors.m_semicolon);
				break;
				case interface_accessors.production_kind.g_interface_accessors_3:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional get ';' attributes-optional set ';'

						TraverseCommon (p_interface_accessors.m_attributes_optional);
						TraverseCommon (p_interface_accessors.m_get);
						TraverseCommon (p_interface_accessors.m_semicolon);
						TraverseCommon (p_interface_accessors.m_attributes_optional_1);
						TraverseCommon (p_interface_accessors.m_set);
						TraverseCommon (p_interface_accessors.m_semicolon_1);
				break;
				case interface_accessors.production_kind.g_interface_accessors_4:
					// traverse syntax tree node associated with production
					// interface-accessors: attributes-optional set ';' attributes-optional get ';'

						TraverseCommon (p_interface_accessors.m_attributes_optional);
						TraverseCommon (p_interface_accessors.m_set);
						TraverseCommon (p_interface_accessors.m_semicolon);
						TraverseCommon (p_interface_accessors.m_attributes_optional_1);
						TraverseCommon (p_interface_accessors.m_get);
						TraverseCommon (p_interface_accessors.m_semicolon_1);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_accessors);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-accessors

		//
		// create syntax tree node associated with production
		// interface-accessors: attributes-optional get ';'

		//

		public interface_accessors interface_accessors_1 (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			interface_accessors p_interface_accessors_ref = new interface_accessors(p_attributes_optional, p_token, p_token_1, 1);
			p_attributes_optional.parent = p_interface_accessors_ref;
			p_token.parent = p_interface_accessors_ref;
			p_token_1.parent = p_interface_accessors_ref;
			Raise_interface_accessors_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_accessors.production_kind.g_interface_accessors_1, p_interface_accessors_ref);
			return p_interface_accessors_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-accessors: attributes-optional set ';'

		//

		public interface_accessors interface_accessors_2 (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			interface_accessors p_interface_accessors_ref = new interface_accessors(p_attributes_optional, p_token, p_token_1, 2);
			p_attributes_optional.parent = p_interface_accessors_ref;
			p_token.parent = p_interface_accessors_ref;
			p_token_1.parent = p_interface_accessors_ref;
			Raise_interface_accessors_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_accessors.production_kind.g_interface_accessors_2, p_interface_accessors_ref);
			return p_interface_accessors_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-accessors: attributes-optional get ';' attributes-optional set ';'

		//

		public interface_accessors interface_accessors_3 (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, attributes_optional p_attributes_optional_1, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3)
		{
			interface_accessors p_interface_accessors_ref = new interface_accessors(p_attributes_optional, p_token, p_token_1, p_attributes_optional_1, p_token_2, p_token_3, 3);
			p_attributes_optional.parent = p_interface_accessors_ref;
			p_token.parent = p_interface_accessors_ref;
			p_token_1.parent = p_interface_accessors_ref;
			p_attributes_optional_1.parent = p_interface_accessors_ref;
			p_token_2.parent = p_interface_accessors_ref;
			p_token_3.parent = p_interface_accessors_ref;
			Raise_interface_accessors_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_accessors.production_kind.g_interface_accessors_3, p_interface_accessors_ref);
			return p_interface_accessors_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-accessors: attributes-optional set ';' attributes-optional get ';'

		//

		public interface_accessors interface_accessors_4 (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, attributes_optional p_attributes_optional_1, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3)
		{
			interface_accessors p_interface_accessors_ref = new interface_accessors(p_attributes_optional, p_token, p_token_1, p_attributes_optional_1, p_token_2, p_token_3, 4);
			p_attributes_optional.parent = p_interface_accessors_ref;
			p_token.parent = p_interface_accessors_ref;
			p_token_1.parent = p_interface_accessors_ref;
			p_attributes_optional_1.parent = p_interface_accessors_ref;
			p_token_2.parent = p_interface_accessors_ref;
			p_token_3.parent = p_interface_accessors_ref;
			Raise_interface_accessors_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_accessors.production_kind.g_interface_accessors_4, p_interface_accessors_ref);
			return p_interface_accessors_ref;
		}
		#endregion
	};
}
